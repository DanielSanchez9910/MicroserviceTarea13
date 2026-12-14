using DataAccessLayer.Entities;
using MongoDB.Driver;

namespace DataAccessLayer.RepositoryContracts;

public interface IOrdersRepository
{
    Task<List<Order>> GetOrdersAsync();
    Task<List<Order>> GetOrdersByConditionAsync(FilterDefinition<Order> filter);
    Task<Order?> GetOrderByConditionAsync(FilterDefinition<Order> filter);
    Task<Order> AddOrderAsync(Order order);
    Task<Order?> UpdateOrderAsync(Order order);
    Task<bool> DeleteOrderAsync(Guid orderID);
}
