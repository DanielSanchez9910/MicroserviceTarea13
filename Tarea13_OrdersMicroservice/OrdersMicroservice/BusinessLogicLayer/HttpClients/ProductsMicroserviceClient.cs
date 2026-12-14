using System.Net;
using System.Net.Http.Json;
using BusinessLogicLayer.Caching;
using BusinessLogicLayer.DTOs;

namespace BusinessLogicLayer.HttpClients;

/// <summary>Cliente HTTP para consultar el microservicio de productos.</summary>
public class ProductsMicroserviceClient
{
    private readonly HttpClient _httpClient;

    private readonly ProductCache _cache;

    public ProductsMicroserviceClient(HttpClient httpClient, ProductCache cache)
    {
        _httpClient = httpClient;
        _cache = cache;
    }

    /// <summary>
    /// Devuelve el producto, o null si no existe o el identificador no es válido.
    /// Cualquier otro error (servidor caído, error 500...) lanza HttpRequestException.
    /// </summary>
    public async Task<ProductDTO?> GetProductByProductID(Guid productID)
    {
        ProductDTO? cached = await _cache.GetAsync(productID);
        if (cached is not null)
            return cached;

        using HttpResponseMessage response =
            await _httpClient.GetAsync($"/api/products/search/product-id/{productID}");

        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.BadRequest)
            return null;

        response.EnsureSuccessStatusCode();
        ProductDTO? product = await response.Content.ReadFromJsonAsync<ProductDTO>();
        if (product is not null)
            await _cache.SetAsync(product);
        return product;
    }
}
