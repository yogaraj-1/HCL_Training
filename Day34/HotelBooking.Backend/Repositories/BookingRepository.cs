using HotelBooking.Data;
using HotelBooking.Models;
using HotelBooking.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace HotelBooking.Repositories;

public class BookingRepository(ApplicationDbContext db) : IBookingRepository
{
    private IQueryable<Booking> WithDetails() =>
        db.Bookings
            .Include(b => b.Hotel)
            .Include(b => b.User)
            .Include(b => b.Items).ThenInclude(i => i.RoomType);

    public Task<List<Booking>> GetAllAsync() =>
        WithDetails().AsNoTracking().AsSplitQuery().OrderByDescending(b => b.BookingDate).ToListAsync();

    public Task<List<Booking>> GetByUserAsync(string userId) =>
        WithDetails().AsNoTracking().AsSplitQuery()
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.BookingDate)
            .ToListAsync();

    public Task<Booking?> GetByIdAsync(int id) =>
        WithDetails().AsSplitQuery().FirstOrDefaultAsync(b => b.BookingId == id);

    public Task<bool> ReferenceExistsAsync(string reference) =>
        db.Bookings.AnyAsync(b => b.BookingReference == reference);

    public async Task AddAsync(Booking booking)
    {
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Booking booking)
    {
        await db.SaveChangesAsync();
    }

    public Task<IDbContextTransaction> BeginTransactionAsync() => db.Database.BeginTransactionAsync();
}
