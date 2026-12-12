
using System.Security.Claims;
using ECommerce.Api.DTO.Orders;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Customer")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // POST: api/orders/checkout
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(
        [FromBody] CheckoutRequestDto dto)
    {
        try
        {
            var userId = GetUserId();

            var order = await _orderService.CheckoutAsync(
                userId,
                dto);

            return CreatedAtAction(
                nameof(GetOrderById),
                new { id = order.OrderId },
                order);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/orders
    [HttpGet]
    public async Task<IActionResult> GetOrderHistory()
    {
        var userId = GetUserId();

        var orders = await _orderService.GetOrderHistoryAsync(userId);

        return Ok(orders);
    }

    // GET: api/orders/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var userId = GetUserId();

        var order = await _orderService.GetOrderByIdAsync(
            id,
            userId);

        if (order is null)
        {
            return NotFound(new { message = "Order not found." });
        }

        return Ok(order);
    }

    // PUT: api/orders/{id}/cancel
    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var userId = GetUserId();

        var cancelled = await _orderService.CancelOrderAsync(
            id,
            userId);

        if (!cancelled)
        {
            return BadRequest(new
            {
                message = "Order not found or cannot be cancelled."
            });
        }

        return Ok(new { message = "Order cancelled successfully." });
    }

    private int GetUserId()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var parsedUserId))
        {
            throw new UnauthorizedAccessException(
                "Invalid user identity.");
        }

        return parsedUserId;
    }
}
