using System.Net;
using System.Net.Http.Json;
using BusinessLogicLayer.DTOs;

namespace BusinessLogicLayer.HttpClients;

/// <summary>Cliente HTTP para consultar el microservicio de usuarios.</summary>
public class UsersMicroserviceClient
{
    private readonly HttpClient _httpClient;

    public UsersMicroserviceClient(HttpClient httpClient) => _httpClient = httpClient;

    /// <summary>Devuelve el usuario, o null si no existe o el identificador no es válido.</summary>
    public async Task<UserDTO?> GetUserByUserID(Guid userID)
    {
        using HttpResponseMessage response = await _httpClient.GetAsync($"/api/users/{userID}");

        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.BadRequest
            or HttpStatusCode.NoContent)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserDTO>();
    }
}
