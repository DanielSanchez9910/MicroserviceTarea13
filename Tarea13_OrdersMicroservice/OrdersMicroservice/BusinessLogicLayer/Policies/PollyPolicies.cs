using Microsoft.Extensions.Logging;
using Polly;
using Polly.Extensions.Http;
using Polly.Timeout;

namespace BusinessLogicLayer.Policies;

public class PollyPolicies : IPollyPolicies
{
    private readonly ILogger<PollyPolicies> _logger;

    public PollyPolicies(ILogger<PollyPolicies> logger) => _logger = logger;

    // Reintenta ante fallos temporales (red, 408, 5xx o tiempo agotado),
    // esperando 1, 2, 4... segundos.
    public IAsyncPolicy<HttpResponseMessage> GetRetryPolicy(int retryCount) =>
        HttpPolicyExtensions.HandleTransientHttpError()
            .Or<TimeoutRejectedException>()
            .WaitAndRetryAsync(retryCount,
                attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)),
                (outcome, delay, attempt, context) =>
                    _logger.LogWarning("Reintento {Attempt} en {Seconds} s", attempt, delay.TotalSeconds));

    // Tras varios fallos seguidos, deja de llamar por un tiempo.
    public IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy(
        int handledEventsAllowedBeforeBreaking, TimeSpan durationOfBreak) =>
        HttpPolicyExtensions.HandleTransientHttpError()
            .Or<TimeoutRejectedException>()
            .CircuitBreakerAsync(handledEventsAllowedBeforeBreaking, durationOfBreak,
                (outcome, duration) =>
                    _logger.LogWarning("Circuito abierto por {Seconds} s", duration.TotalSeconds),
                () => _logger.LogInformation("Circuito cerrado: el servicio volvió a responder"));

    // Tiempo máximo de cada intento.
    public IAsyncPolicy<HttpResponseMessage> GetTimeoutPolicy(TimeSpan timeout) =>
        Policy.TimeoutAsync<HttpResponseMessage>(timeout, (context, limit, task) =>
        {
            _logger.LogWarning("La petición superó los {Seconds} s", limit.TotalSeconds);
            return Task.CompletedTask;
        });
}
