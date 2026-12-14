using BusinessLogicLayer.Caching;

namespace OrdersMicroservice.API.Messaging;

public class ProductDeletionConsumer : RabbitMQConsumer<ProductDeletionMessage>
{
    private readonly IServiceScopeFactory _scopes;

    public ProductDeletionConsumer(IServiceScopeFactory scopes, ILogger<ProductDeletionConsumer> logger)
        : base("orders.product.delete.cache", "product.delete", logger) => _scopes = scopes;

    protected override async Task ProcessAsync(ProductDeletionMessage message)
    {
        if (message.ProductID == Guid.Empty)
            throw new ArgumentException("Mensaje sin ProductID.");

        using var scope = _scopes.CreateScope();
        await scope.ServiceProvider.GetRequiredService<ProductCache>().RemoveAsync(message.ProductID);
    }
}
