using HotelBooking.Data;
using HotelBooking.Models;
using HotelBooking.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Repositories;

public class RoomTypeRepository(ApplicationDbContext db) : IRoomTypeRepository
{
    private IQueryable<RoomType> WithDetails() =>
        db.RoomTypes
            .Include(r => r.Hotel)
            .Include(r => r.RoomTypeAmenities).ThenInclude(ra => ra.Amenity);

    public Task<List<RoomType>> GetByHotelAsync(int hotelId, bool includeInactive) =>
        WithDetails()
            .AsNoTracking()
            .Where(r => r.HotelId == hotelId && (includeInactive || r.IsActive))
            .OrderBy(r => r.PricePerNight)
            .ToListAsync();

    public Task<RoomType?> GetByIdAsync(int id) =>
        WithDetails().FirstOrDefaultAsync(r => r.RoomTypeId == id);

    public Task<List<RoomType>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var list = ids.Distinct().ToList();
        return WithDetails().Where(r => list.Contains(r.RoomTypeId)).ToListAsync();
    }

    public Task<bool> HasBookingsAsync(int id) => db.BookingItems.AnyAsync(i => i.RoomTypeId == id);

    public async Task AddAsync(RoomType roomType)
    {
        db.RoomTypes.Add(roomType);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(RoomType roomType)
    {
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(RoomType roomType)
    {
        db.RoomTypes.Remove(roomType);
        await db.SaveChangesAsync();
    }
}
