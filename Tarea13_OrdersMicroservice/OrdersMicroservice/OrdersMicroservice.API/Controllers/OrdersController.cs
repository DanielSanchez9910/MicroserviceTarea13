using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace OrdersMicroservice.API.Controllers;

[ApiController]
[Route("api/orders")]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly IOrdersService _ordersService;

    public OrdersController(IOrdersService ordersService) => _ordersService = ordersService;

    /// <summary>Todos los pedidos.</summary>
    [HttpGet]
    public async Task<ActionResult<List<OrderResponse>>> GetOrders() =>
        Ok(await _ordersService.GetOrdersAsync());

    /// <summary>Un pedido por su identificador.</summary>
    [HttpGet("search/orderid/{orderID}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderResponse>> GetByOrderID(Guid orderID)
    {
        var order = await _ordersService.GetOrderByOrderIDAsync(orderID);
        if (order is null)
            return Problem(detail: "No existe un pedido con ese identificador.", statusCode: 404);
        return Ok(order);
    }

    /// <summary>Pedidos que incluyen un producto.</summary>
    [HttpGet("search/productid/{productID}")]
    public async Task<ActionResult<List<OrderResponse>>> GetByProductID(Guid productID) =>
        Ok(await _ordersService.GetOrdersByProductIDAsync(productID));

    /// <summary>Pedidos de una fecha (formato año-mes-día).</summary>
    [HttpGet("search/orderDate/{orderDate}")]
    public async Task<ActionResult<List<OrderResponse>>> GetByOrderDate(DateTime orderDate) =>
        Ok(await _ordersService.GetOrdersByOrderDateAsync(orderDate));
}
