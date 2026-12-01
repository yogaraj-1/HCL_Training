using HotelBooking.Data;
using HotelBooking.Models;
using HotelBooking.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Repositories;

public class AmenityRepository(ApplicationDbContext db) : IAmenityRepository
{
    public Task<List<Amenity>> GetAllAsync() =>
        db.Amenities.AsNoTracking().OrderBy(a => a.Name).ToListAsync();

    public Task<Amenity?> GetByIdAsync(int id) =>
        db.Amenities.FirstOrDefaultAsync(a => a.AmenityId == id);

    public Task<List<Amenity>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var list = ids.Distinct().ToList();
        return db.Amenities.Where(a => list.Contains(a.AmenityId)).ToListAsync();
    }

    public Task<bool> NameExistsAsync(string name, int? excludeId = null) =>
        db.Amenities.AnyAsync(a => a.Name == name && (excludeId == null || a.AmenityId != excludeId));

    public async Task AddAsync(Amenity amenity)
    {
        db.Amenities.Add(amenity);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Amenity amenity)
    {
        db.Amenities.Update(amenity);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Amenity amenity)
    {
        db.Amenities.Remove(amenity);
        await db.SaveChangesAsync();
    }
}
