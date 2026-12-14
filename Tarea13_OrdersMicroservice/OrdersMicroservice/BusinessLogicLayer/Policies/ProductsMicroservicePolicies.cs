using System.Net;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Bulkhead;

namespace BusinessLogicLayer.Policies;

/// <summary>Productos: respuesta alternativa (fallback) + límite de llamadas simultáneas (bulkhead).</summary>
public class ProductsMicroservicePolicies
{
    private const int MaxParallel = 10;
    private const int MaxQueued = 40;

    private readonly ILogger<ProductsMicroservicePolicies> _logger;

    // Una sola instancia para que el límite valga para todas las peticiones.
    public IAsyncPolicy<HttpResponseMessage> CombinedPolicy { get; }

    public ProductsMicroservicePolicies(ILogger<ProductsMicroservicePolicies> logger)
    {
        _logger = logger;
        CombinedPolicy = Policy.WrapAsync(
            GetFallbackPolicy(),
            GetBulkheadPolicy(MaxParallel, MaxQueued));
    }

    // Responde 503. No inventa un producto, para no aprobar pedidos con datos falsos.
    // Los códigos 404 y 400 pasan sin cambios.
    public IAsyncPolicy<HttpResponseMessage> GetFallbackPolicy() =>
        Policy<HttpResponseMessage>
            .Handle<HttpRequestException>()
            .Or<BulkheadRejectedException>()
            .OrResult(r => (int)r.StatusCode >= 500 || r.StatusCode == HttpStatusCode.RequestTimeout)
            .FallbackAsync(
                cancellationToken => Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)),
                outcome =>
                {
                    _logger.LogWarning(outcome.Exception, "Productos no disponible: se usa la respuesta alternativa");
                    return Task.CompletedTask;
                });

    public IAsyncPolicy<HttpResponseMessage> GetBulkheadPolicy(int maxParallel, int maxQueued) =>
        Policy.BulkheadAsync<HttpResponseMessage>(maxParallel, maxQueued, context =>
        {
            _logger.LogWarning("Demasiadas peticiones simultáneas a productos");
            return Task.CompletedTask;
        });
}
