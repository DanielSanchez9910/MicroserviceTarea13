namespace OrdersMicroservice.API.Messaging;

/// <summary>Inicia el consumidor junto con la aplicación y reintenta si RabbitMQ no está listo.</summary>
public class ProductDeletionHostedService : BackgroundService
{
    private readonly ProductDeletionConsumer _consumer;
    private readonly ILogger<ProductDeletionHostedService> _logger;

    public ProductDeletionHostedService(ProductDeletionConsumer consumer,
        ILogger<ProductDeletionHostedService> logger)
    {
        _consumer = consumer;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield(); // no retrasa el arranque de la API

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _consumer.Start();
                return;
            }
            catch (Exception ex)
            {
                _consumer.Dispose();
                _logger.LogError(ex, "No se pudo conectar con RabbitMQ; se reintenta en 5 s");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}
