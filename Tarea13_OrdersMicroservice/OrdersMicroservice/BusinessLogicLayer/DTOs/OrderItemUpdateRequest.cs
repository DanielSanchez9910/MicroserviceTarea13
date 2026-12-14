namespace BusinessLogicLayer.DTOs;

public record OrderItemUpdateRequest(Guid ProductID, decimal UnitPrice, int Quantity);
