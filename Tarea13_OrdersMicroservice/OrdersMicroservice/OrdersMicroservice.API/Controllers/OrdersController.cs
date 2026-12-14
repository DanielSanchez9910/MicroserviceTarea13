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
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrdersService ordersService, ILogger<OrdersController> logger)
    {
        _ordersService = ordersService;
        _logger = logger;
    }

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

    /// <summary>Crea un pedido.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<OrderResponse>> AddOrder(OrderAddRequest request)
    {
        // Si los datos no son válidos, el middleware responde 400.
        var order = await _ordersService.AddOrderAsync(request);

        // 201 Created, con la dirección para consultar el pedido nuevo.
        return CreatedAtAction(nameof(GetByOrderID), new { orderID = order.OrderID }, order);
    }

    /// <summary>Actualiza un pedido existente.</summary>
    [HttpPut("{orderID}")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<OrderResponse>> UpdateOrder(Guid orderID, OrderUpdateRequest request)
    {
        if (orderID != request.OrderID)
        {
            _logger.LogWarning("El OrderID de la dirección ({Url}) no coincide con el del cuerpo ({Body})",
                orderID, request.OrderID);
            return Problem(detail: "El OrderID de la dirección no coincide con el de los datos.", statusCode: 400);
        }

        var order = await _ordersService.UpdateOrderAsync(request);
        if (order is null)
        {
            _logger.LogWarning("No se pudo actualizar: el pedido {OrderID} no existe", orderID);
            return Problem(detail: "No existe un pedido con ese identificador.", statusCode: 404);
        }
        return Ok(order);
    }

    /// <summary>Elimina un pedido.</summary>
    [HttpDelete("{orderID}")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> DeleteOrder(Guid orderID)
    {
        if (orderID == Guid.Empty)
            return Problem(detail: "El OrderID no puede estar vacío.", statusCode: 400);

        bool deleted = await _ordersService.DeleteOrderAsync(orderID);
        if (!deleted)
        {
            _logger.LogWarning("No se pudo eliminar: el pedido {OrderID} no existe", orderID);
            return Problem(detail: "No existe un pedido con ese identificador.", statusCode: 404);
        }
        return Ok(true);
    }
}
