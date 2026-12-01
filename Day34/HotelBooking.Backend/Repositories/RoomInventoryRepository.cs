using HotelBooking.Data;
using HotelBooking.Models;
using HotelBooking.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Repositories;

public class RoomInventoryRepository(ApplicationDbContext db) : IRoomInventoryRepository
{
    public Task<List<RoomInventory>> GetRangeAsync(IEnumerable<int> roomTypeIds, DateOnly from, DateOnly to)
    {
        var ids = roomTypeIds.Distinct().ToList();
        return db.RoomInventories
            .Where(i => ids.Contains(i.RoomTypeId) && i.InventoryDate >= from && i.InventoryDate <= to)
            .OrderBy(i => i.InventoryDate)
            .ToListAsync();
    }

    public Task<RoomInventory?> GetAsync(int roomTypeId, DateOnly date) =>
        db.RoomInventories.FirstOrDefaultAsync(i => i.RoomTypeId == roomTypeId && i.InventoryDate == date);

    public async Task AddAsync(RoomInventory inventory)
    {
        db.RoomInventories.Add(inventory);
        await db.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<RoomInventory> inventory)
    {
        db.RoomInventories.AddRange(inventory);
        await db.SaveChangesAsync();
    }

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
