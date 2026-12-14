using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DataAccessLayer.Entities;

/// <summary>Producto incluido en un pedido (va dentro del documento del pedido).</summary>
public class OrderItem
{
    [BsonRepresentation(BsonType.String)]
    public Guid ProductID { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal TotalPrice { get; set; }
}
