using HotelBooking.DTOs;

namespace HotelBooking.Services.Interfaces;

public interface IBookingService
{
    Task<BookingDto> CreateAsync(string userId, CreateBookingRequestDto request);
    Task<List<BookingDto>> GetMineAsync(string userId);
    Task<List<BookingDto>> GetAllAsync();
    Task<BookingDto> GetByIdAsync(int id, string userId, bool isAdmin);
    Task CancelAsync(int id, string userId, bool isAdmin);
    Task UpdateStatusAsync(int id, int status);
}
