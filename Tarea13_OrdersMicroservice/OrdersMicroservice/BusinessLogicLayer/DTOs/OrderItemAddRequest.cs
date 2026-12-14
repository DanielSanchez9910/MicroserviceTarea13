namespace BusinessLogicLayer.DTOs;

public record OrderItemAddRequest(Guid ProductID, decimal UnitPrice, int Quantity);
