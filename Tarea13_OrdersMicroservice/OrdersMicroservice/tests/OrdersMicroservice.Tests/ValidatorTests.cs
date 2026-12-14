using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Validators;
using Xunit;

namespace OrdersMicroservice.Tests;

public class ValidatorTests
{
    private readonly OrderAddRequestValidator _orderValidator = new(new OrderItemAddRequestValidator());

    [Fact]
    public void Pedido_correcto_es_valido()
    {
        var order = new OrderAddRequest(Guid.NewGuid(), DateTime.UtcNow,
            new List<OrderItemAddRequest> { new(Guid.NewGuid(), 10m, 2) });

        Assert.True(_orderValidator.Validate(order).IsValid);
    }

    [Fact]
    public void Pedido_sin_productos_no_es_valido()
    {
        var order = new OrderAddRequest(Guid.NewGuid(), DateTime.UtcNow, new List<OrderItemAddRequest>());

        Assert.False(_orderValidator.Validate(order).IsValid);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(10, 0)]
    [InlineData(-5, 1)]
    public void Producto_con_precio_o_cantidad_incorrectos_no_es_valido(int price, int quantity)
    {
        var item = new OrderItemAddRequest(Guid.NewGuid(), price, quantity);

        Assert.False(new OrderItemAddRequestValidator().Validate(item).IsValid);
    }
}
