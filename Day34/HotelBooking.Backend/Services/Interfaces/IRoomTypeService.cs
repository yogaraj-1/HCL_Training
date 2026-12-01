using HotelBooking.DTOs;

namespace HotelBooking.Services.Interfaces;

public interface IRoomTypeService
{
    Task<List<RoomTypeDto>> GetByHotelAsync(int hotelId, bool includeInactive);
    Task<RoomTypeDto> GetByIdAsync(int id, bool includeInactive);
    Task<RoomTypeDto> CreateAsync(RoomTypeRequestDto request);
    Task<RoomTypeDto> UpdateAsync(int id, RoomTypeRequestDto request);
    Task DeleteAsync(int id);
}
