using AutoMapper;
using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.HttpClients;
using BusinessLogicLayer.ServiceContracts;
using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;
using FluentValidation;
using FluentValidation.Results;
using MongoDB.Driver;
using Polly;

namespace BusinessLogicLayer.Services;

public class OrdersService : IOrdersService
{
    private readonly IOrdersRepository _repository;
    private readonly IMapper _mapper;
    private readonly IValidator<OrderAddRequest> _addValidator;
    private readonly IValidator<OrderUpdateRequest> _updateValidator;

    private readonly ProductsMicroserviceClient _productsClient;

    private readonly UsersMicroserviceClient _usersClient;

    public OrdersService(IOrdersRepository repository, IMapper mapper,
        IValidator<OrderAddRequest> addValidator, IValidator<OrderUpdateRequest> updateValidator,
        ProductsMicroserviceClient productsClient, UsersMicroserviceClient usersClient)
    {
        _repository = repository;
        _mapper = mapper;
        _addValidator = addValidator;
        _updateValidator = updateValidator;
        _productsClient = productsClient;
        _usersClient = usersClient;
    }

    public async Task<List<OrderResponse>> GetOrdersAsync() =>
        await ToResponsesAsync(await _repository.GetOrdersAsync());

    public async Task<OrderResponse?> GetOrderByOrderIDAsync(Guid orderID)
    {
        var filter = Builders<Order>.Filter.Eq(o => o.OrderID, orderID);
        var order = await _repository.GetOrderByConditionAsync(filter);
        return order is null ? null : await ToResponseAsync(order);
    }

    public async Task<List<OrderResponse>> GetOrdersByProductIDAsync(Guid productID)
    {
        var filter = Builders<Order>.Filter.ElemMatch(o => o.OrderItems, i => i.ProductID == productID);
        return await ToResponsesAsync(await _repository.GetOrdersByConditionAsync(filter));
    }

    public async Task<List<OrderResponse>> GetOrdersByOrderDateAsync(DateTime orderDate)
    {
        // Todo el día indicado (en hora UTC), sin importar la hora del pedido.
        var start = DateTime.SpecifyKind(orderDate.Date, DateTimeKind.Utc);
        var filter = Builders<Order>.Filter.Gte(o => o.OrderDate, start)
                   & Builders<Order>.Filter.Lt(o => o.OrderDate, start.AddDays(1));
        return await ToResponsesAsync(await _repository.GetOrdersByConditionAsync(filter));
    }

    public async Task<OrderResponse> AddOrderAsync(OrderAddRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        await _addValidator.ValidateAndThrowAsync(request);
        var products = await ValidateProductsAsync(request.OrderItems.Select(i => i.ProductID));

        var order = _mapper.Map<Order>(request);
        CalculateTotals(order);
        var response = _mapper.Map<OrderResponse>(await _repository.AddOrderAsync(order));
        AddProductDetails(response, products);
        await AddUserDetailsAsync(new List<OrderResponse> { response });
        return response;
    }

    public async Task<OrderResponse?> UpdateOrderAsync(OrderUpdateRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        await _updateValidator.ValidateAndThrowAsync(request);
        var products = await ValidateProductsAsync(request.OrderItems.Select(i => i.ProductID));

        var order = _mapper.Map<Order>(request);
        CalculateTotals(order);
        var updated = await _repository.UpdateOrderAsync(order);
        if (updated is null)
            return null;

        var response = _mapper.Map<OrderResponse>(updated);
        AddProductDetails(response, products);
        await AddUserDetailsAsync(new List<OrderResponse> { response });
        return response;
    }

    public Task<bool> DeleteOrderAsync(Guid orderID) => _repository.DeleteOrderAsync(orderID);

    // Todos los productos deben existir antes de guardar el pedido.
    private async Task<Dictionary<Guid, ProductDTO?>> ValidateProductsAsync(IEnumerable<Guid> productIDs)
    {
        var failures = new List<ValidationFailure>();
        var products = new Dictionary<Guid, ProductDTO?>();

        foreach (Guid productID in productIDs.Distinct())
        {
            products[productID] = await _productsClient.GetProductByProductID(productID);
            if (products[productID] is null)
                failures.Add(new ValidationFailure("ProductID", $"El producto {productID} no existe o no es válido."));
        }

        // El middleware convierte esta excepción en una respuesta 400.
        if (failures.Count > 0)
            throw new ValidationException(failures);

        return products;
    }

    private async Task<OrderResponse> ToResponseAsync(Order order) =>
        (await ToResponsesAsync(new List<Order> { order }))[0];

    // Consulta cada producto una sola vez, aunque aparezca en varios pedidos.
    private async Task<List<OrderResponse>> ToResponsesAsync(List<Order> orders)
    {
        var responses = _mapper.Map<List<OrderResponse>>(orders);
        var products = new Dictionary<Guid, ProductDTO?>();
        bool serviceAvailable = true;

        foreach (var item in responses.SelectMany(o => o.OrderItems))
        {
            if (!serviceAvailable || products.ContainsKey(item.ProductID))
                continue;

            try
            {
                products[item.ProductID] = await _productsClient.GetProductByProductID(item.ProductID);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or ExecutionRejectedException)
            {
                // Si el servicio de productos falla, los pedidos se muestran igual.
                serviceAvailable = false;
            }
        }

        foreach (var response in responses)
            AddProductDetails(response, products);

        await AddUserDetailsAsync(responses);
        return responses;
    }

    private void AddProductDetails(OrderResponse order, Dictionary<Guid, ProductDTO?> products)
    {
        foreach (var item in order.OrderItems)
        {
            if (products.TryGetValue(item.ProductID, out var product) && product is not null)
                _mapper.Map(product, item);
            else
                item.ProductName = "Información del producto no disponible";
        }
    }

    // Consulta cada usuario una sola vez. Si el servicio falla, no se interrumpe la petición.
    private async Task AddUserDetailsAsync(List<OrderResponse> orders)
    {
        var users = new Dictionary<Guid, UserDTO?>();
        bool serviceAvailable = true;

        foreach (var order in orders)
        {
            if (serviceAvailable && !users.ContainsKey(order.UserID))
            {
                try
                {
                    users[order.UserID] = await _usersClient.GetUserByUserID(order.UserID);
                }
                catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or ExecutionRejectedException)
                {
                    serviceAvailable = false;
                }
            }

            if (users.TryGetValue(order.UserID, out var user) && user is not null)
            {
                _mapper.Map(user, order);
            }
            else
            {
                order.UserPersonName = "Información del usuario no disponible";
                order.Email = null;
            }
        }
    }

    private static void CalculateTotals(Order order)
    {
        foreach (var item in order.OrderItems)
            item.TotalPrice = item.UnitPrice * item.Quantity;

        order.TotalBill = order.OrderItems.Sum(i => i.TotalPrice);
    }
}
