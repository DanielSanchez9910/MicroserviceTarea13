using AutoMapper;
using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.ServiceContracts;
using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;
using FluentValidation;
using MongoDB.Driver;

namespace BusinessLogicLayer.Services;

public class OrdersService : IOrdersService
{
    private readonly IOrdersRepository _repository;
    private readonly IMapper _mapper;
    private readonly IValidator<OrderAddRequest> _addValidator;
    private readonly IValidator<OrderUpdateRequest> _updateValidator;

    public OrdersService(IOrdersRepository repository, IMapper mapper,
        IValidator<OrderAddRequest> addValidator, IValidator<OrderUpdateRequest> updateValidator)
    {
        _repository = repository;
        _mapper = mapper;
        _addValidator = addValidator;
        _updateValidator = updateValidator;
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

        var order = _mapper.Map<Order>(request);
        CalculateTotals(order);
        return _mapper.Map<OrderResponse>(await _repository.AddOrderAsync(order));
    }

    public async Task<OrderResponse?> UpdateOrderAsync(OrderUpdateRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        await _updateValidator.ValidateAndThrowAsync(request);

        var order = _mapper.Map<Order>(request);
        CalculateTotals(order);
        var updated = await _repository.UpdateOrderAsync(order);
        return updated is null ? null : _mapper.Map<OrderResponse>(updated);
    }

    public Task<bool> DeleteOrderAsync(Guid orderID) => _repository.DeleteOrderAsync(orderID);

    private static void CalculateTotals(Order order)
    {
        foreach (var item in order.OrderItems)
            item.TotalPrice = item.UnitPrice * item.Quantity;

        order.TotalBill = order.OrderItems.Sum(i => i.TotalPrice);
    }
}
