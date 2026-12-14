using System.Text.Json;
using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;
using MongoDB.Driver;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace OrdersMicroservice.API.Messaging;

/// <summary>Escucha los avisos de productos eliminados.</summary>
public sealed class ProductDeletionConsumer : IDisposable
{
    private const string RoutingKey = "product.delete";
    private const string Queue = "orders.product.delete.queue";
    private const string DeadExchange = "orders.dead.exchange";
    private const string DeadQueue = "orders.product.delete.dead";

    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<ProductDeletionConsumer> _logger;
    private IConnection? _connection;
    private IModel? _channel;

    public ProductDeletionConsumer(IServiceScopeFactory scopes, ILogger<ProductDeletionConsumer> logger)
    {
        _scopes = scopes;
        _logger = logger;
    }

    public void Start()
    {
        var factory = new ConnectionFactory
        {
            HostName = Env("RABBITMQ_HOST", "localhost"),
            Port = int.Parse(Env("RABBITMQ_PORT", "5672")),
            UserName = Env("RABBITMQ_USER", "guest"),
            Password = Env("RABBITMQ_PASSWORD", "guest"),
            DispatchConsumersAsync = true,
            AutomaticRecoveryEnabled = true
        };
        string exchange = Env("RABBITMQ_PRODUCTS_EXCHANGE", "products.exchange");

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        // Los mensajes que no se puedan procesar van a una cola aparte.
        _channel.ExchangeDeclare(DeadExchange, ExchangeType.Fanout, durable: true);
        _channel.QueueDeclare(DeadQueue, durable: true, exclusive: false, autoDelete: false);
        _channel.QueueBind(DeadQueue, DeadExchange, string.Empty);

        _channel.ExchangeDeclare(exchange, ExchangeType.Direct, durable: true);
        _channel.QueueDeclare(Queue, durable: true, exclusive: false, autoDelete: false,
            arguments: new Dictionary<string, object> { ["x-dead-letter-exchange"] = DeadExchange });
        _channel.QueueBind(Queue, exchange, RoutingKey);
        _channel.BasicQos(0, 1, false);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += HandleAsync;
        _channel.BasicConsume(Queue, autoAck: false, consumer);
        _logger.LogInformation("Escuchando la cola {Queue}", Queue);
    }

    private async Task HandleAsync(object sender, BasicDeliverEventArgs args)
    {
        try
        {
            var message = JsonSerializer.Deserialize<ProductDeletionMessage>(args.Body.Span);
            if (message is null || message.ProductID == Guid.Empty)
                throw new JsonException("Mensaje sin ProductID.");

            using var scope = _scopes.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IOrdersRepository>();
            var filter = Builders<Order>.Filter.ElemMatch(o => o.OrderItems, i => i.ProductID == message.ProductID);
            var orders = await repository.GetOrdersByConditionAsync(filter);

            // No se modifican los pedidos: son el historial de compras.
            _logger.LogInformation("Producto eliminado {ProductID} ({Name}). Pedidos que lo incluyen: {Count}",
                message.ProductID, message.ProductName, orders.Count);

            _channel!.BasicAck(args.DeliveryTag, false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo procesar el aviso de producto eliminado");
            _channel!.BasicNack(args.DeliveryTag, false, requeue: false);
        }
    }

    private static string Env(string name, string fallback) =>
        Environment.GetEnvironmentVariable(name) ?? fallback;

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
    }
}
