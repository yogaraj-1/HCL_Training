using HotelBooking.DTOs;

namespace HotelBooking.Services.Interfaces;

public interface IHotelService
{
    Task<List<HotelDto>> GetAllAsync(HotelSearchDto search, bool includeInactive);
    Task<HotelDto> GetByIdAsync(int id, bool includeInactive);
    Task<HotelDto> CreateAsync(HotelRequestDto request);
    Task<HotelDto> UpdateAsync(int id, HotelRequestDto request);
    Task DeleteAsync(int id);
    Task UpdateAmenitiesAsync(int id, List<int> amenityIds);
}
