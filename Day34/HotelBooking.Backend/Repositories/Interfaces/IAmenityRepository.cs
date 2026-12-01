using HotelBooking.Models;

namespace HotelBooking.Repositories.Interfaces;

public interface IAmenityRepository
{
    Task<List<Amenity>> GetAllAsync();
    Task<Amenity?> GetByIdAsync(int id);
    Task<List<Amenity>> GetByIdsAsync(IEnumerable<int> ids);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
    Task AddAsync(Amenity amenity);
    Task UpdateAsync(Amenity amenity);
    Task DeleteAsync(Amenity amenity);
}
