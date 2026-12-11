
using System.Security.Claims;
using ECommerce.Api.DTO.Cart;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize(Roles = "Customer")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private int GetUserId()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var id))
            throw new UnauthorizedAccessException(
                "Invalid user identity.");

        return id;
    }

    // GET: api/cart
    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var userId = GetUserId();

        var result = await _cartService.GetCartAsync(userId);

        return Ok(result);
    }

    // POST: api/cart/items
    [HttpPost("items")]
    public async Task<IActionResult> AddItem(
        [FromBody] AddCartItemDto dto)
    {
        try
        {
            var userId = GetUserId();

            var result = await _cartService.AddItemAsync(
                userId,
                dto);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/cart/items/{id}
    [HttpPut("items/{id:int}")]
    public async Task<IActionResult> UpdateItem(
        int id,
        [FromBody] UpdateCartItemDto dto)
    {
        try
        {
            var userId = GetUserId();

            var result = await _cartService.UpdateItemAsync(
                userId,
                id,
                dto);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE: api/cart/items/{id}
    [HttpDelete("items/{id:int}")]
    public async Task<IActionResult> RemoveItem(int id)
    {
        var userId = GetUserId();

        var result = await _cartService.RemoveItemAsync(
            userId,
            id);

        if (!result)
            return NotFound(new
            {
                message = "Cart item not found."
            });

        return Ok(new
        {
            message = "Cart item removed successfully."
        });
    }
}
