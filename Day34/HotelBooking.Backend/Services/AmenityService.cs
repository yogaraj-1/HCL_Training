using HotelBooking.DTOs;
using HotelBooking.Middleware;
using HotelBooking.Models;
using HotelBooking.Repositories.Interfaces;
using HotelBooking.Services.Interfaces;

namespace HotelBooking.Services;

public class AmenityService(IAmenityRepository amenities) : IAmenityService
{
    public async Task<List<AmenityDto>> GetAllAsync() =>
        (await amenities.GetAllAsync()).Select(Map).ToList();

    public async Task<AmenityDto> CreateAsync(AmenityRequestDto request)
    {
        var name = request.Name.Trim();
        if (await amenities.NameExistsAsync(name))
            throw new ConflictException($"An amenity named '{name}' already exists.");

        var amenity = new Amenity { Name = name, Description = request.Description?.Trim() };
        await amenities.AddAsync(amenity);
        return Map(amenity);
    }

    public async Task<AmenityDto> UpdateAsync(int id, AmenityRequestDto request)
    {
        var amenity = await amenities.GetByIdAsync(id) ?? throw new NotFoundException("Amenity not found.");

        var name = request.Name.Trim();
        if (await amenities.NameExistsAsync(name, id))
            throw new ConflictException($"An amenity named '{name}' already exists.");

        amenity.Name = name;
        amenity.Description = request.Description?.Trim();
        await amenities.UpdateAsync(amenity);
        return Map(amenity);
    }

    public async Task DeleteAsync(int id)
    {
        var amenity = await amenities.GetByIdAsync(id) ?? throw new NotFoundException("Amenity not found.");
        await amenities.DeleteAsync(amenity);
    }

    private static AmenityDto Map(Amenity a) => new()
    {
        AmenityId = a.AmenityId,
        Name = a.Name,
        Description = a.Description
    };
}
