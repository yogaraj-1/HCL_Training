using HotelBooking.DTOs;
using HotelBooking.Models;

namespace HotelBooking.Services.Interfaces;

public interface IRoomInventoryService
{
    Task<List<RoomAvailabilityDto>> CheckAvailabilityAsync(int hotelId, DateOnly checkIn, DateOnly checkOut, int guests);
    Task<List<RoomInventoryDto>> GetInventoryAsync(int roomTypeId, DateOnly from, DateOnly to);
    Task SetInventoryAsync(int roomTypeId, SetRoomInventoryRequestDto request);

    /// <summary>For each room type, the number of rooms free on every night of [checkIn, checkOut).</summary>
    Task<Dictionary<int, int>> GetMinAvailabilityAsync(IEnumerable<RoomType> roomTypes, DateOnly checkIn, DateOnly checkOut);

    /// <summary>Takes <paramref name="quantity"/> rooms off every night of the stay; throws ConflictException if short.</summary>
    Task ReserveAsync(RoomType roomType, DateOnly checkIn, DateOnly checkOut, int quantity);

    /// <summary>Puts rooms back (used on cancellation).</summary>
    Task ReleaseAsync(RoomType roomType, DateOnly checkIn, DateOnly checkOut, int quantity);
}
