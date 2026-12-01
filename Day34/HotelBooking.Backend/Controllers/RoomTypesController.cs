using HotelBooking.Authorization;
using HotelBooking.DTOs;
using HotelBooking.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomTypesController(IRoomTypeService roomTypes) : ControllerBase
{
    [HttpGet("hotel/{hotelId:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<List<RoomTypeDto>>> GetByHotel(int hotelId) =>
        Ok(await roomTypes.GetByHotelAsync(hotelId, User.IsInRole(Roles.Admin)));

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<RoomTypeDto>> GetById(int id) =>
        Ok(await roomTypes.GetByIdAsync(id, User.IsInRole(Roles.Admin)));

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<RoomTypeDto>> Create(RoomTypeRequestDto request)
    {
        var created = await roomTypes.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.RoomTypeId }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<RoomTypeDto>> Update(int id, RoomTypeRequestDto request) =>
        Ok(await roomTypes.UpdateAsync(id, request));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        await roomTypes.DeleteAsync(id);
        return NoContent();
    }
}
