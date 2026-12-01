using HotelBooking.Authorization;
using HotelBooking.DTOs;
using HotelBooking.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Controllers;

[ApiController]
[Route("api/[controller]")]   // -> /api/roominventory (routes are case-insensitive)
public class RoomInventoryController(IRoomInventoryService inventory) : ControllerBase
{
    // Public: used by the hotel details page.
    [HttpGet("availability")]
    [AllowAnonymous]
    public async Task<ActionResult<List<RoomAvailabilityDto>>> CheckAvailability(
        [FromQuery] int hotelId,
        [FromQuery] DateOnly checkInDate,
        [FromQuery] DateOnly checkOutDate,
        [FromQuery] int guests = 1) =>
        Ok(await inventory.CheckAvailabilityAsync(hotelId, checkInDate, checkOutDate, guests));

    [HttpGet("roomtype/{roomTypeId:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<List<RoomInventoryDto>>> GetInventory(
        int roomTypeId,
        [FromQuery] DateOnly fromDate,
        [FromQuery] DateOnly toDate) =>
        Ok(await inventory.GetInventoryAsync(roomTypeId, fromDate, toDate));

    [HttpPut("roomtype/{roomTypeId:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> SetInventory(int roomTypeId, SetRoomInventoryRequestDto request)
    {
        await inventory.SetInventoryAsync(roomTypeId, request);
        return NoContent();
    }
}
