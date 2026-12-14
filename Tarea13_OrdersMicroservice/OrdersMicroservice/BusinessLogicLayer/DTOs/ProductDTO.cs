namespace BusinessLogicLayer.DTOs;

/// <summary>Producto que devuelve el microservicio de productos.</summary>
public record ProductDTO(Guid ProductID, string? ProductName, string? Category, double UnitPrice, int QuantityInStock);
