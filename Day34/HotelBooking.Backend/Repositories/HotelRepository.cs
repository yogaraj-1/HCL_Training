using HotelBooking.Data;
using HotelBooking.DTOs;
using HotelBooking.Models;
using HotelBooking.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Repositories;

public class HotelRepository(ApplicationDbContext db) : IHotelRepository
{
    public async Task<List<Hotel>> SearchAsync(HotelSearchDto search, bool includeInactive, int? skip, int? take)
    {
        var query = db.Hotels
            .AsNoTracking()
            .Include(h => h.Images)
            .Include(h => h.HotelAmenities).ThenInclude(ha => ha.Amenity)
            .Include(h => h.RoomTypes)
            .AsSplitQuery()
            .AsQueryable();

        if (!includeInactive)
            query = query.Where(h => h.IsActive);

        if (!string.IsNullOrWhiteSpace(search.SearchTerm))
        {
            var term = search.SearchTerm.Trim();
            query = query.Where(h =>
                h.Name.Contains(term) || h.City.Contains(term) || h.State.Contains(term) ||
                h.Country.Contains(term) || h.Address.Contains(term) || h.Description.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(search.City))
        {
            var city = search.City.Trim();
            query = query.Where(h => h.City.Contains(city));
        }

        if (search.StarRating.HasValue)
            query = query.Where(h => h.StarRating == search.StarRating.Value);

        var ordered = query.OrderByDescending(h => h.StarRating).ThenBy(h => h.Name).AsQueryable();

        if (skip.HasValue) ordered = ordered.Skip(skip.Value);
        if (take.HasValue) ordered = ordered.Take(take.Value);

        return await ordered.ToListAsync();
    }

    public Task<Hotel?> GetByIdAsync(int id) =>
        db.Hotels
            .Include(h => h.Images)
            .Include(h => h.HotelAmenities).ThenInclude(ha => ha.Amenity)
            .AsSplitQuery()
            .FirstOrDefaultAsync(h => h.HotelId == id);

    public Task<bool> ExistsAsync(int id) => db.Hotels.AnyAsync(h => h.HotelId == id);

    public Task<bool> HasBookingsAsync(int id) => db.Bookings.AnyAsync(b => b.HotelId == id);

    public async Task AddAsync(Hotel hotel)
    {
        db.Hotels.Add(hotel);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Hotel hotel)
    {
        // The entity is tracked (loaded by GetByIdAsync); SaveChanges picks up all changes.
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Hotel hotel)
    {
        db.Hotels.Remove(hotel);
        await db.SaveChangesAsync();
    }
}
