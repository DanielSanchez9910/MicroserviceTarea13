// Pedido de ejemplo para probar las consultas.
db = db.getSiblingDB("OrdersDatabase");
db.orders.insertOne({
  _id: "11111111-1111-1111-1111-111111111111",
  UserID: "22222222-2222-2222-2222-222222222222",
  OrderDate: ISODate("2026-12-14T15:00:00Z"),
  TotalBill: NumberDecimal("50.00"),
  OrderItems: [{
    ProductID: "33333333-3333-3333-3333-333333333333",
    UnitPrice: NumberDecimal("25.00"),
    Quantity: 2,
    TotalPrice: NumberDecimal("50.00")
  }]
});
