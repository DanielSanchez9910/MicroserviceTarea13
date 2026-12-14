using BusinessLogicLayer.Caching;
using BusinessLogicLayer.DTOs;

namespace OrdersMicroservice.API.Messaging;

public class ProductUpdateConsumer : RabbitMQConsumer<ProductUpdateMessage>
{
    private readonly IServiceScopeFactory _scopes;

    public ProductUpdateConsumer(IServiceScopeFactory scopes, ILogger<ProductUpdateConsumer> logger)
        : base("orders.product.update.cache", "product.update", logger) => _scopes = scopes;

    protected override async Task ProcessAsync(ProductUpdateMessage message)
    {
        if (message.ProductID == Guid.Empty)
            throw new ArgumentException("Mensaje sin ProductID.");

        using var scope = _scopes.CreateScope();
        var cache = scope.ServiceProvider.GetRequiredService<ProductCache>();

        // Si el mensaje viene incompleto es mejor borrar la copia que guardar datos a medias.
        if (string.IsNullOrWhiteSpace(message.ProductName))
            await cache.RemoveAsync(message.ProductID);
        else
            await cache.SetAsync(new ProductDTO(message.ProductID, message.ProductName,
                message.Category, message.UnitPrice, message.QuantityInStock));
    }
}
