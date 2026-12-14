using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BusinessLogicLayer.DTOs;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Polly;

namespace BusinessLogicLayer.HttpClients;

/// <summary>Consulta usuarios, con caché en Redis y datos de respaldo.</summary>
public class UsersMicroserviceClient
{
    private static readonly DistributedCacheEntryOptions CacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5), // vida máxima
        SlidingExpiration = TimeSpan.FromMinutes(1)                // vence si no se usa
    };

    private readonly HttpClient _httpClient;
    private readonly IDistributedCache _cache;
    private readonly ILogger<UsersMicroserviceClient> _logger;

    public UsersMicroserviceClient(HttpClient httpClient, IDistributedCache cache,
        ILogger<UsersMicroserviceClient> logger)
    {
        _httpClient = httpClient;
        _cache = cache;
        _logger = logger;
    }

    /// <summary>
    /// Devuelve el usuario; null si no existe (404) o el id no es válido (400);
    /// o datos de respaldo si el servicio no está disponible.
    /// </summary>
    public async Task<UserDTO?> GetUserByUserID(Guid userID)
    {
        string key = $"user:{userID}";

        UserDTO? cached = await ReadCacheAsync(key);
        if (cached is not null)
        {
            _logger.LogInformation("Usuario {UserID} obtenido de la caché", userID);
            return cached;
        }

        try
        {
            using HttpResponseMessage response = await _httpClient.GetAsync($"/api/users/{userID}");

            if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.BadRequest
                or HttpStatusCode.NoContent)
            {
                _logger.LogWarning("Usuario {UserID}: la API respondió {Status}", userID, (int)response.StatusCode);
                return null;
            }

            response.EnsureSuccessStatusCode(); // 503 y demás errores van al respaldo

            UserDTO? user = await response.Content.ReadFromJsonAsync<UserDTO>();
            if (user is not null)
            {
                _logger.LogInformation("Usuario {UserID} obtenido de la API", userID);
                await WriteCacheAsync(key, user);
            }
            return user;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException
                                       or JsonException or ExecutionRejectedException)
        {
            // ExecutionRejectedException: circuito abierto, tiempo agotado o límite lleno.
            _logger.LogError(ex, "Usuarios no disponible: se usan datos de respaldo para {UserID}", userID);
            return new UserDTO(userID, null, "Usuario temporalmente no disponible", null);
        }
    }

    // Si Redis falla, se sigue trabajando sin caché.
    private async Task<UserDTO?> ReadCacheAsync(string key)
    {
        try
        {
            string? json = await _cache.GetStringAsync(key);
            return json is null ? null : JsonSerializer.Deserialize<UserDTO>(json);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo leer la caché ({Key})", key);
            return null;
        }
    }

    private async Task WriteCacheAsync(string key, UserDTO user)
    {
        try
        {
            await _cache.SetStringAsync(key, JsonSerializer.Serialize(user), CacheOptions);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo escribir en la caché ({Key})", key);
        }
    }
}
