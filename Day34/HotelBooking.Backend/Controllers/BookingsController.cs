using HotelBooking.Authorization;
using HotelBooking.DTOs;
using HotelBooking.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController(IBookingService bookings) : ControllerBase
{
    // ----- Customer -----
    [HttpPost]
    [Authorize(Roles = Roles.Customer)]
    public async Task<ActionResult<BookingDto>> Create(CreateBookingRequestDto request)
    {
        var created = await bookings.CreateAsync(User.GetUserId(), request);
        return CreatedAtAction(nameof(GetById), new { id = created.BookingId }, created);
    }

    [HttpGet("my-bookings")]
    public async Task<ActionResult<List<BookingDto>>> GetMine() =>
        Ok(await bookings.GetMineAsync(User.GetUserId()));

    // Owner or admin.
    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        await bookings.CancelAsync(id, User.GetUserId(), User.IsInRole(Roles.Admin));
        return NoContent();
    }

    // Owner or admin.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookingDto>> GetById(int id) =>
        Ok(await bookings.GetByIdAsync(id, User.GetUserId(), User.IsInRole(Roles.Admin)));

    // ----- Admin -----
    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<List<BookingDto>>> GetAll() => Ok(await bookings.GetAllAsync());

    [HttpPut("{id:int}/status")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> UpdateStatus(int id, UpdateBookingStatusDto request)
    {
        await bookings.UpdateStatusAsync(id, request.Status);
        return NoContent();
    }
}
