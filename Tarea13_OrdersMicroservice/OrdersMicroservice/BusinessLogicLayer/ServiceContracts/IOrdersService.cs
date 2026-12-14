using BusinessLogicLayer.DTOs;

namespace BusinessLogicLayer.ServiceContracts;

public interface IOrdersService
{
    Task<List<OrderResponse>> GetOrdersAsync();
    Task<OrderResponse?> GetOrderByOrderIDAsync(Guid orderID);
    Task<List<OrderResponse>> GetOrdersByProductIDAsync(Guid productID);
    Task<List<OrderResponse>> GetOrdersByOrderDateAsync(DateTime orderDate);
    Task<OrderResponse> AddOrderAsync(OrderAddRequest request);
    Task<OrderResponse?> UpdateOrderAsync(OrderUpdateRequest request);
    Task<bool> DeleteOrderAsync(Guid orderID);
}
