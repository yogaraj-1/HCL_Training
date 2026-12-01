using HotelBooking.Authorization;
using HotelBooking.DTOs;
using HotelBooking.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AmenitiesController(IAmenityService amenities) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<AmenityDto>>> GetAll() => Ok(await amenities.GetAllAsync());

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<AmenityDto>> Create(AmenityRequestDto request)
    {
        var created = await amenities.CreateAsync(request);
        return CreatedAtAction(nameof(GetAll), new { id = created.AmenityId }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<AmenityDto>> Update(int id, AmenityRequestDto request) =>
        Ok(await amenities.UpdateAsync(id, request));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        await amenities.DeleteAsync(id);
        return NoContent();
    }
}
