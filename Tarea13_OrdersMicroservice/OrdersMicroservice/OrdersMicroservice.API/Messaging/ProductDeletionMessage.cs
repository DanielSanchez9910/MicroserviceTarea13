namespace OrdersMicroservice.API.Messaging;

public record ProductDeletionMessage(Guid ProductID, string? ProductName, DateTime DeletedAt);
