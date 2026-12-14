using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;
using MongoDB.Driver;

namespace DataAccessLayer.Repositories;

public class OrdersRepository : IOrdersRepository
{
    private const string CollectionName = "orders";
    private readonly IMongoCollection<Order> _orders;

    public OrdersRepository(IMongoDatabase database)
    {
        _orders = database.GetCollection<Order>(CollectionName);
    }

    public Task<List<Order>> GetOrdersAsync() =>
        _orders.Find(Builders<Order>.Filter.Empty).ToListAsync();

    public Task<List<Order>> GetOrdersByConditionAsync(FilterDefinition<Order> filter) =>
        _orders.Find(filter).ToListAsync();

    public async Task<Order?> GetOrderByConditionAsync(FilterDefinition<Order> filter) =>
        await _orders.Find(filter).FirstOrDefaultAsync();

    public async Task<Order> AddOrderAsync(Order order)
    {
        order.OrderID = Guid.NewGuid();
        await _orders.InsertOneAsync(order);
        return order;
    }

    public async Task<Order?> UpdateOrderAsync(Order order)
    {
        var result = await _orders.ReplaceOneAsync(o => o.OrderID == order.OrderID, order);
        return result.MatchedCount > 0 ? order : null;
    }

    public async Task<bool> DeleteOrderAsync(Guid orderID)
    {
        var result = await _orders.DeleteOneAsync(o => o.OrderID == orderID);
        return result.DeletedCount > 0;
    }
}
