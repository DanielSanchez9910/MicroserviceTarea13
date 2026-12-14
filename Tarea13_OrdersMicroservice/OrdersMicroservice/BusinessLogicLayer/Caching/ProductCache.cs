using System.Text.Json;
using BusinessLogicLayer.DTOs;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace BusinessLogicLayer.Caching;

/// <summary>Productos en Redis con la clave product:{ProductID}. Un fallo de Redis no detiene el servicio.</summary>
public class ProductCache
{
    // Vencimiento de 5 minutos: limita cuánto tiempo puede quedar un dato desactualizado.
    private static readonly DistributedCacheEntryOptions Options = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(300)
    };

    private readonly IDistributedCache _cache;
    private readonly ILogger<ProductCache> _logger;

    public ProductCache(IDistributedCache cache, ILogger<ProductCache> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    private static string Key(Guid productID) => $"product:{productID}";

    public async Task<ProductDTO?> GetAsync(Guid productID)
    {
        try
        {
            string? json = await _cache.GetStringAsync(Key(productID));
            return json is null ? null : JsonSerializer.Deserialize<ProductDTO>(json);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo leer de la caché el producto {ProductID}", productID);
            return null;
        }
    }

    public async Task SetAsync(ProductDTO product)
    {
        try
        {
            await _cache.SetStringAsync(Key(product.ProductID), JsonSerializer.Serialize(product), Options);
            _logger.LogInformation("Caché actualizada: producto {ProductID}", product.ProductID);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo actualizar la caché del producto {ProductID}", product.ProductID);
        }
    }

    public async Task RemoveAsync(Guid productID)
    {
        try
        {
            await _cache.RemoveAsync(Key(productID));
            _logger.LogInformation("Caché invalidada: producto {ProductID}", productID);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo borrar de la caché el producto {ProductID}", productID);
        }
    }
}
