using HotelBooking.DTOs;
using HotelBooking.Models;

namespace HotelBooking.Repositories.Interfaces;

public interface IHotelRepository
{
    /// <summary>Hotels (with images, amenities and room types) matching the text/city/star filters.</summary>
    Task<List<Hotel>> SearchAsync(HotelSearchDto search, bool includeInactive, int? skip, int? take);

    Task<Hotel?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> HasBookingsAsync(int id);
    Task AddAsync(Hotel hotel);
    Task UpdateAsync(Hotel hotel);
    Task DeleteAsync(Hotel hotel);
}
