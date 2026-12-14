using System.Text.Json;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace ProductsMicroservice.Messaging;

public class ProductEventsPublisher : IProductEventsPublisher
{
    private readonly ILogger<ProductEventsPublisher> _logger;

    public ProductEventsPublisher(ILogger<ProductEventsPublisher> logger) => _logger = logger;

    public void PublishDeleted(ProductDeletionMessage message)
    {
        try
        {
            var factory = new ConnectionFactory
            {
                HostName = Env("RABBITMQ_HOST", "localhost"),
                Port = int.Parse(Env("RABBITMQ_PORT", "5672")),
                UserName = Env("RABBITMQ_USER", "guest"),
                Password = Env("RABBITMQ_PASSWORD", "guest")
            };
            string exchange = Env("RABBITMQ_PRODUCTS_EXCHANGE", "products.headers.exchange");

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();
            channel.ExchangeDeclare(exchange, ExchangeType.Headers, durable: true);

            var properties = channel.CreateBasicProperties();
            properties.Persistent = true;
            properties.ContentType = "application/json";

            properties.Headers = new Dictionary<string, object> { ["event"] = "product.delete" };

            channel.BasicPublish(exchange, string.Empty, properties,
                JsonSerializer.SerializeToUtf8Bytes(message));
            _logger.LogInformation("Aviso publicado: producto {ProductID} eliminado", message.ProductID);
        }
        catch (Exception ex)
        {
            // El producto ya se borró: se registra el fallo y no se interrumpe la petición.
            _logger.LogError(ex, "No se pudo publicar la eliminación de {ProductID}", message.ProductID);
        }
    }

    private static string Env(string name, string fallback) =>
        Environment.GetEnvironmentVariable(name) ?? fallback;
}
