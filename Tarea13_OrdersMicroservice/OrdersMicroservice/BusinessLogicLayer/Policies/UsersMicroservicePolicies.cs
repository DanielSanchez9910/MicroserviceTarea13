using Polly;

namespace BusinessLogicLayer.Policies;

/// <summary>Usuarios: límite de simultáneas + reintentos + cortacircuitos + tiempo límite.</summary>
public class UsersMicroservicePolicies
{
    private const int RetryCount = 3;
    private const int FailuresBeforeBreaking = 5;
    private static readonly TimeSpan BreakDuration = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan AttemptTimeout = TimeSpan.FromSeconds(2);

    // Se crea una sola vez: el cortacircuitos necesita recordar los fallos anteriores.
    public IAsyncPolicy<HttpResponseMessage> CombinedPolicy { get; }

    public UsersMicroservicePolicies(IPollyPolicies policies)
    {
        CombinedPolicy = Policy.WrapAsync(
            Policy.BulkheadAsync<HttpResponseMessage>(10, 40),
            policies.GetRetryPolicy(RetryCount),                                      // exterior
            policies.GetCircuitBreakerPolicy(FailuresBeforeBreaking, BreakDuration),
            policies.GetTimeoutPolicy(AttemptTimeout));                               // interior
    }
}
