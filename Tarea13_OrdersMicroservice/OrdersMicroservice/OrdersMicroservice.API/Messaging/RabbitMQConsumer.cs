using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace OrdersMicroservice.API.Messaging;

/// <summary>Base común: conexión, cola ligada por encabezados (headers) y confirmación de mensajes.</summary>
public abstract class RabbitMQConsumer<TMessage> : BackgroundService where TMessage : class
{
    private const string DeadExchange = "orders.dead.exchange";
    private const string DeadQueue = "orders.products.dead";

    private readonly string _queue;
    private readonly string _eventName;
    private IConnection? _connection;
    private IModel? _channel;

    protected ILogger Logger { get; }

    protected RabbitMQConsumer(string queue, string eventName, ILogger logger)
    {
        _queue = queue;
        _eventName = eventName;
        Logger = logger;
    }

    protected abstract Task ProcessAsync(TMessage message);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield(); // no retrasa el arranque de la API

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                Connect();
                return;
            }
            catch (Exception ex)
            {
                Close();
                Logger.LogError(ex, "No se pudo conectar con RabbitMQ; se reintenta en 5 s");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private void Connect()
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
        string exchange = Env("RABBITMQ_PRODUCTS_EXCHANGE", "products.headers.exchange");

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        // Los mensajes que no se puedan procesar van a una cola aparte.
        _channel.ExchangeDeclare(DeadExchange, ExchangeType.Fanout, durable: true);
        _channel.QueueDeclare(DeadQueue, durable: true, exclusive: false, autoDelete: false);
        _channel.QueueBind(DeadQueue, DeadExchange, string.Empty);

        _channel.ExchangeDeclare(exchange, ExchangeType.Headers, durable: true);
        _channel.QueueDeclare(_queue, durable: true, exclusive: false, autoDelete: false,
            arguments: new Dictionary<string, object> { ["x-dead-letter-exchange"] = DeadExchange });
        _channel.QueueBind(_queue, exchange, string.Empty,
            new Dictionary<string, object> { ["x-match"] = "all", ["event"] = _eventName });
        _channel.BasicQos(0, 10, false);

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += HandleAsync;
        _channel.BasicConsume(_queue, autoAck: false, consumer);
        Logger.LogInformation("Escuchando la cola {Queue}", _queue);
    }

    private async Task HandleAsync(object sender, BasicDeliverEventArgs args)
    {
        try
        {
            var message = JsonSerializer.Deserialize<TMessage>(args.Body.Span)
                ?? throw new JsonException("Mensaje vacío.");
            await ProcessAsync(message);
            _channel!.BasicAck(args.DeliveryTag, false);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "No se pudo procesar un mensaje de {Queue}", _queue);
            _channel!.BasicNack(args.DeliveryTag, false, requeue: false);
        }
    }

    private static string Env(string name, string fallback) =>
        Environment.GetEnvironmentVariable(name) ?? fallback;

    private void Close()
    {
        _channel?.Dispose();
        _connection?.Dispose();
    }

    public override void Dispose()
    {
        Close();
        base.Dispose();
    }
}
