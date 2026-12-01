using HotelBooking.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace HotelBooking.Repositories.Interfaces;

public interface IBookingRepository
{
    Task<List<Booking>> GetAllAsync();
    Task<List<Booking>> GetByUserAsync(string userId);
    Task<Booking?> GetByIdAsync(int id);
    Task<bool> ReferenceExistsAsync(string reference);
    Task AddAsync(Booking booking);
    Task UpdateAsync(Booking booking);
    Task<IDbContextTransaction> BeginTransactionAsync();
}
