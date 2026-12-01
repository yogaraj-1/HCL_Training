using HotelBooking.DTOs;
using HotelBooking.Middleware;
using HotelBooking.Models;
using HotelBooking.Repositories.Interfaces;
using HotelBooking.Services.Interfaces;

namespace HotelBooking.Services;

public class BookingService(
    IBookingRepository bookings,
    IHotelRepository hotels,
    IRoomTypeRepository roomTypes,
    IRoomInventoryService inventory) : IBookingService
{
    private const int MaxStayNights = 30;

    public async Task<BookingDto> CreateAsync(string userId, CreateBookingRequestDto request)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (request.CheckInDate < today)
            throw new BadRequestException("Check-in date cannot be in the past.");
        if (request.CheckOutDate <= request.CheckInDate)
            throw new BadRequestException("Check-out date must be after check-in date.");

        var nights = request.CheckOutDate.DayNumber - request.CheckInDate.DayNumber;
        if (nights > MaxStayNights)
            throw new BadRequestException($"A booking cannot be longer than {MaxStayNights} nights.");

        var hotel = await hotels.GetByIdAsync(request.HotelId);
        if (hotel is null || !hotel.IsActive)
            throw new NotFoundException("Hotel not found.");

        // Merge duplicate room types and ignore empty lines.
        var lines = request.Items
            .Where(i => i.Quantity > 0)
            .GroupBy(i => i.RoomTypeId)
            .Select(g => (RoomTypeId: g.Key, Quantity: g.Sum(x => x.Quantity)))
            .ToList();
        if (lines.Count == 0)
            throw new BadRequestException("Select at least one room.");

        var rooms = (await roomTypes.GetByIdsAsync(lines.Select(l => l.RoomTypeId))).ToDictionary(r => r.RoomTypeId);
        foreach (var line in lines)
        {
            if (!rooms.TryGetValue(line.RoomTypeId, out var rt) || rt.HotelId != hotel.HotelId || !rt.IsActive)
                throw new BadRequestException($"Room type {line.RoomTypeId} is not available at this hotel.");
        }

        await using var tx = await bookings.BeginTransactionAsync();

        var booking = new Booking
        {
            BookingReference = await NewReferenceAsync(),
            HotelId = hotel.HotelId,
            UserId = userId,
            CheckInDate = request.CheckInDate,
            CheckOutDate = request.CheckOutDate,
            BookingDate = DateTime.UtcNow,
            BookingStatus = BookingStatus.Pending
        };

        foreach (var (roomTypeId, quantity) in lines)
        {
            var rt = rooms[roomTypeId];
            await inventory.ReserveAsync(rt, request.CheckInDate, request.CheckOutDate, quantity);

            booking.Items.Add(new BookingItem
            {
                RoomTypeId = rt.RoomTypeId,
                Quantity = quantity,
                PricePerNight = rt.PricePerNight,
                SubTotal = rt.PricePerNight * quantity * nights
            });
        }

        booking.TotalAmount = booking.Items.Sum(i => i.SubTotal);
        await bookings.AddAsync(booking);
        await tx.CommitAsync();

        return Map((await bookings.GetByIdAsync(booking.BookingId))!);
    }

    public async Task<List<BookingDto>> GetMineAsync(string userId) =>
        (await bookings.GetByUserAsync(userId)).Select(Map).ToList();

    public async Task<List<BookingDto>> GetAllAsync() =>
        (await bookings.GetAllAsync()).Select(Map).ToList();

    public async Task<BookingDto> GetByIdAsync(int id, string userId, bool isAdmin)
    {
        var booking = await bookings.GetByIdAsync(id) ?? throw new NotFoundException("Booking not found.");
        EnsureAccess(booking, userId, isAdmin);
        return Map(booking);
    }

    public async Task CancelAsync(int id, string userId, bool isAdmin)
    {
        var booking = await bookings.GetByIdAsync(id) ?? throw new NotFoundException("Booking not found.");
        EnsureAccess(booking, userId, isAdmin);

        if (booking.BookingStatus is not (BookingStatus.Pending or BookingStatus.Confirmed))
            throw new ConflictException($"A {booking.BookingStatus.ToString().ToLower()} booking cannot be cancelled.");

        await CancelAndReleaseAsync(booking);
    }

    public async Task UpdateStatusAsync(int id, int status)
    {
        if (!Enum.IsDefined(typeof(BookingStatus), status))
            throw new BadRequestException("Invalid booking status.");

        var newStatus = (BookingStatus)status;
        var booking = await bookings.GetByIdAsync(id) ?? throw new NotFoundException("Booking not found.");

        if (booking.BookingStatus == newStatus)
            return;
        if (booking.BookingStatus == BookingStatus.Cancelled)
            throw new ConflictException("A cancelled booking cannot be changed (its rooms were already released).");

        if (newStatus == BookingStatus.Cancelled)
        {
            if (booking.BookingStatus == BookingStatus.Completed)
                throw new ConflictException("A completed booking cannot be cancelled.");
            await CancelAndReleaseAsync(booking);
            return;
        }

        booking.BookingStatus = newStatus;
        await bookings.UpdateAsync(booking);
    }

    // ---------- helpers ----------

    private async Task CancelAndReleaseAsync(Booking booking)
    {
        await using var tx = await bookings.BeginTransactionAsync();

        foreach (var item in booking.Items)
            await inventory.ReleaseAsync(item.RoomType, booking.CheckInDate, booking.CheckOutDate, item.Quantity);

        booking.BookingStatus = BookingStatus.Cancelled;
        await bookings.UpdateAsync(booking);
        await tx.CommitAsync();
    }

    private static void EnsureAccess(Booking booking, string userId, bool isAdmin)
    {
        if (!isAdmin && booking.UserId != userId)
            throw new ForbiddenException("You do not have access to this booking.");
    }

    private async Task<string> NewReferenceAsync()
    {
        string reference;
        do
        {
            reference = $"BK{DateTime.UtcNow:yyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        }
        while (await bookings.ReferenceExistsAsync(reference));

        return reference;
    }

    private static BookingDto Map(Booking b) => new()
    {
        BookingId = b.BookingId,
        BookingReference = b.BookingReference,
        HotelId = b.HotelId,
        HotelName = b.Hotel?.Name ?? string.Empty,
        UserId = b.UserId,
        CustomerName = b.User?.FullName ?? string.Empty,
        CheckInDate = b.CheckInDate,
        CheckOutDate = b.CheckOutDate,
        BookingDate = b.BookingDate,
        TotalAmount = b.TotalAmount,
        BookingStatus = b.BookingStatus.ToString(),
        Items = b.Items.Select(i => new BookingItemDto
        {
            BookingItemId = i.BookingItemId,
            RoomTypeId = i.RoomTypeId,
            RoomTypeName = i.RoomType?.Name ?? string.Empty,
            Quantity = i.Quantity,
            PricePerNight = i.PricePerNight,
            SubTotal = i.SubTotal
        }).ToList()
    };
}
