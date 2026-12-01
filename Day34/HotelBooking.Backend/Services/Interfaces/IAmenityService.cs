using HotelBooking.DTOs;

namespace HotelBooking.Services.Interfaces;

public interface IAmenityService
{
    Task<List<AmenityDto>> GetAllAsync();
    Task<AmenityDto> CreateAsync(AmenityRequestDto request);
    Task<AmenityDto> UpdateAsync(int id, AmenityRequestDto request);
    Task DeleteAsync(int id);
}
