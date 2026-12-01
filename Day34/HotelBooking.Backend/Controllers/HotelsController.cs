using HotelBooking.Authorization;
using HotelBooking.DTOs;
using HotelBooking.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelsController(IHotelService hotels) : ControllerBase
{
    // Public. Admins (token present) also see inactive hotels.
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<HotelDto>>> GetAll([FromQuery] HotelSearchDto search) =>
        Ok(await hotels.GetAllAsync(search, User.IsInRole(Roles.Admin)));

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<HotelDto>> GetById(int id) =>
        Ok(await hotels.GetByIdAsync(id, User.IsInRole(Roles.Admin)));

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<HotelDto>> Create(HotelRequestDto request)
    {
        var created = await hotels.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.HotelId }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<HotelDto>> Update(int id, HotelRequestDto request) =>
        Ok(await hotels.UpdateAsync(id, request));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        await hotels.DeleteAsync(id);
        return NoContent();
    }

    [HttpPut("{id:int}/amenities")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> UpdateAmenities(int id, UpdateHotelAmenitiesDto request)
    {
        await hotels.UpdateAmenitiesAsync(id, request.AmenityIds);
        return NoContent();
    }
}
