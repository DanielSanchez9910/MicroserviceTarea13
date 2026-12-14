using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DataAccessLayer.Entities;

/// <summary>Pedido. Se guarda en la colección "orders" de MongoDB.</summary>
public class Order
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid OrderID { get; set; }

    [BsonRepresentation(BsonType.String)]
    public Guid UserID { get; set; }

    public DateTime OrderDate { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal TotalBill { get; set; }

    public List<OrderItem> OrderItems { get; set; } = new();
}
