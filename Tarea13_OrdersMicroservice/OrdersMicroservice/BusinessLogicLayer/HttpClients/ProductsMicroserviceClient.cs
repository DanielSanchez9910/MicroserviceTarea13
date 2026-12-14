using System.Net;
using System.Net.Http.Json;
using BusinessLogicLayer.DTOs;

namespace BusinessLogicLayer.HttpClients;

/// <summary>Cliente HTTP para consultar el microservicio de productos.</summary>
public class ProductsMicroserviceClient
{
    private readonly HttpClient _httpClient;

    public ProductsMicroserviceClient(HttpClient httpClient) => _httpClient = httpClient;

    /// <summary>
    /// Devuelve el producto, o null si no existe o el identificador no es válido.
    /// Cualquier otro error (servidor caído, error 500...) lanza HttpRequestException.
    /// </summary>
    public async Task<ProductDTO?> GetProductByProductID(Guid productID)
    {
        using HttpResponseMessage response =
            await _httpClient.GetAsync($"/api/products/search/product-id/{productID}");

        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.BadRequest)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductDTO>();
    }
}
