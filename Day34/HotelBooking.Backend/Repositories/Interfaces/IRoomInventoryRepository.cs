using HotelBooking.Models;

namespace HotelBooking.Repositories.Interfaces;

public interface IRoomInventoryRepository
{
    /// <summary>Stored rows for the given room types with from &lt;= date &lt;= to (inclusive). Tracked.</summary>
    Task<List<RoomInventory>> GetRangeAsync(IEnumerable<int> roomTypeIds, DateOnly from, DateOnly to);

    Task<RoomInventory?> GetAsync(int roomTypeId, DateOnly date);
    Task AddAsync(RoomInventory inventory);
    Task AddRangeAsync(IEnumerable<RoomInventory> inventory);
    Task SaveChangesAsync();
}
