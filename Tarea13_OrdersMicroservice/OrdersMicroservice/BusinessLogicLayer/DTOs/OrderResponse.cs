namespace BusinessLogicLayer.DTOs;

public class OrderResponse
{
    public Guid OrderID { get; set; }
    public Guid UserID { get; set; }
    public string? UserPersonName { get; set; }
    public string? Email { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalBill { get; set; }
    public List<OrderItemResponse> OrderItems { get; set; } = new();
}

public class OrderItemResponse
{
    public Guid ProductID { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
    public string? ProductName { get; set; }
    public string? Category { get; set; }
}
