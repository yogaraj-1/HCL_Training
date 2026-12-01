using HotelBooking.Models;

namespace HotelBooking.Repositories.Interfaces;

public interface IRoomTypeRepository
{
    Task<List<RoomType>> GetByHotelAsync(int hotelId, bool includeInactive);
    Task<RoomType?> GetByIdAsync(int id);
    Task<List<RoomType>> GetByIdsAsync(IEnumerable<int> ids);
    Task<bool> HasBookingsAsync(int id);
    Task AddAsync(RoomType roomType);
    Task UpdateAsync(RoomType roomType);
    Task DeleteAsync(RoomType roomType);
}
