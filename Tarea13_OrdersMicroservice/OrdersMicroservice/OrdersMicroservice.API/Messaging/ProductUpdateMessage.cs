namespace OrdersMicroservice.API.Messaging;

public record ProductUpdateMessage(Guid ProductID, string? ProductName, string? Category,
    double UnitPrice, int QuantityInStock);
