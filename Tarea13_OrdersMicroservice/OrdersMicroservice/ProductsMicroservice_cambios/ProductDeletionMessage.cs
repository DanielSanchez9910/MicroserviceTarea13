namespace ProductsMicroservice.Messaging; // ajuste al espacio de nombres de su proyecto

public record ProductDeletionMessage(Guid ProductID, string? ProductName, DateTime DeletedAt);
