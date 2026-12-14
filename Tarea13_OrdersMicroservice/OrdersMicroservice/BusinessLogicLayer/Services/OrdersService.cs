using AutoMapper;
using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.HttpClients;
using BusinessLogicLayer.ServiceContracts;
using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;
using FluentValidation;
using FluentValidation.Results;
using MongoDB.Driver;

namespace BusinessLogicLayer.Services;

public class OrdersService : IOrdersService
{
    private readonly IOrdersRepository _repository;
    private readonly IMapper _mapper;
    private readonly IValidator<OrderAddRequest> _addValidator;
    private readonly IValidator<OrderUpdateRequest> _updateValidator;

    private readonly ProductsMicroserviceClient _productsClient;

    public OrdersService(IOrdersRepository repository, IMapper mapper,
        IValidator<OrderAddRequest> addValidator, IValidator<OrderUpdateRequest> updateValidator,
        ProductsMicroserviceClient productsClient)
    {
        _repository = repository;
        _mapper = mapper;
        _addValidator = addValidator;
        _updateValidator = updateValidator;
        _productsClient = productsClient;
    }

    public async Task<List<OrderResponse>> GetOrdersAsync() =>
        _mapper.Map<List<OrderResponse>>(await _repository.GetOrdersAsync());

    public async Task<OrderResponse?> GetOrderByOrderIDAsync(Guid orderID)
    {
        var filter = Builders<Order>.Filter.Eq(o => o.OrderID, orderID);
        var order = await _repository.GetOrderByConditionAsync(filter);
        return order is null ? null : _mapper.Map<OrderResponse>(order);
    }

    public async Task<List<OrderResponse>> GetOrdersByProductIDAsync(Guid productID)
    {
        var filter = Builders<Order>.Filter.ElemMatch(o => o.OrderItems, i => i.ProductID == productID);
        return _mapper.Map<List<OrderResponse>>(await _repository.GetOrdersByConditionAsync(filter));
    }

    public async Task<List<OrderResponse>> GetOrdersByOrderDateAsync(DateTime orderDate)
    {
        // Todo el día indicado (en hora UTC), sin importar la hora del pedido.
        var start = DateTime.SpecifyKind(orderDate.Date, DateTimeKind.Utc);
        var filter = Builders<Order>.Filter.Gte(o => o.OrderDate, start)
                   & Builders<Order>.Filter.Lt(o => o.OrderDate, start.AddDays(1));
        return _mapper.Map<List<OrderResponse>>(await _repository.GetOrdersByConditionAsync(filter));
    }

    public async Task<OrderResponse> AddOrderAsync(OrderAddRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        await _addValidator.ValidateAndThrowAsync(request);
        await ValidateProductsAsync(request.OrderItems.Select(i => i.ProductID));

        var order = _mapper.Map<Order>(request);
        CalculateTotals(order);
        return _mapper.Map<OrderResponse>(await _repository.AddOrderAsync(order));
    }

    public async Task<OrderResponse?> UpdateOrderAsync(OrderUpdateRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        await _updateValidator.ValidateAndThrowAsync(request);
        await ValidateProductsAsync(request.OrderItems.Select(i => i.ProductID));

        var order = _mapper.Map<Order>(request);
        CalculateTotals(order);
        var updated = await _repository.UpdateOrderAsync(order);
        return updated is null ? null : _mapper.Map<OrderResponse>(updated);
    }

    public Task<bool> DeleteOrderAsync(Guid orderID) => _repository.DeleteOrderAsync(orderID);

    // Todos los productos deben existir antes de guardar el pedido.
    private async Task ValidateProductsAsync(IEnumerable<Guid> productIDs)
    {
        var failures = new List<ValidationFailure>();

        foreach (Guid productID in productIDs.Distinct())
        {
            if (await _productsClient.GetProductByProductID(productID) is null)
                failures.Add(new ValidationFailure("ProductID", $"El producto {productID} no existe o no es válido."));
        }

        // El middleware convierte esta excepción en una respuesta 400.
        if (failures.Count > 0)
            throw new ValidationException(failures);
    }

    private static void CalculateTotals(Order order)
    {
        foreach (var item in order.OrderItems)
            item.TotalPrice = item.UnitPrice * item.Quantity;

        order.TotalBill = order.OrderItems.Sum(i => i.TotalPrice);
    }
}
