using HotelBooking.DTOs;
using HotelBooking.Middleware;
using HotelBooking.Models;
using HotelBooking.Repositories.Interfaces;
using HotelBooking.Services.Interfaces;

namespace HotelBooking.Services;

/// <summary>
/// Stock rules: a night with a stored RoomInventory row uses that row; a night without one
/// has all of the room type's TotalRooms available.
/// </summary>
public class RoomInventoryService(
    IRoomInventoryRepository inventory,
    IRoomTypeRepository roomTypes,
    IHotelRepository hotels) : IRoomInventoryService
{
    private const int MaxStayNights = 90;
    private const int MaxInventoryRangeDays = 366;

    public async Task<List<RoomAvailabilityDto>> CheckAvailabilityAsync(int hotelId, DateOnly checkIn, DateOnly checkOut, int guests)
    {
        ValidateStay(checkIn, checkOut);

        var hotel = await hotels.GetByIdAsync(hotelId);
        if (hotel is null || !hotel.IsActive)
            throw new NotFoundException("Hotel not found.");

        guests = Math.Max(1, guests);
        var rooms = (await roomTypes.GetByHotelAsync(hotelId, includeInactive: false))
            .Where(r => r.Capacity >= guests)
            .ToList();

        var rows = await LoadRowsAsync(rooms, checkIn, checkOut);

        var result = new List<RoomAvailabilityDto>();
        foreach (var room in rooms)
        {
            var daily = Nights(checkIn, checkOut)
                .Select(d => new RoomAvailabilityDateDto { Date = d, AvailableRooms = FreeOn(room, rows, d) })
                .ToList();

            result.Add(new RoomAvailabilityDto
            {
                RoomTypeId = room.RoomTypeId,
                RoomTypeName = room.Name,
                PricePerNight = room.PricePerNight,
                Capacity = room.Capacity,
                AvailableRooms = daily.Count == 0 ? 0 : daily.Min(x => x.AvailableRooms),
                DailyAvailability = daily
            });
        }

        return result;
    }

    public async Task<Dictionary<int, int>> GetMinAvailabilityAsync(IEnumerable<RoomType> roomTypeList, DateOnly checkIn, DateOnly checkOut)
    {
        ValidateStay(checkIn, checkOut);

        var rooms = roomTypeList.ToList();
        var rows = await LoadRowsAsync(rooms, checkIn, checkOut);

        return rooms.ToDictionary(
            r => r.RoomTypeId,
            r => Nights(checkIn, checkOut).Min(d => FreeOn(r, rows, d)));
    }

    public async Task<List<RoomInventoryDto>> GetInventoryAsync(int roomTypeId, DateOnly from, DateOnly to)
    {
        if (to < from)
            throw new BadRequestException("'toDate' must not be before 'fromDate'.");
        if (to.DayNumber - from.DayNumber + 1 > MaxInventoryRangeDays)
            throw new BadRequestException($"Date range cannot exceed {MaxInventoryRangeDays} days.");

        var room = await roomTypes.GetByIdAsync(roomTypeId) ?? throw new NotFoundException("Room type not found.");
        var rows = (await inventory.GetRangeAsync(new[] { roomTypeId }, from, to))
            .ToDictionary(r => r.InventoryDate);

        var result = new List<RoomInventoryDto>();
        for (var d = from; d <= to; d = d.AddDays(1))
        {
            rows.TryGetValue(d, out var row);
            result.Add(new RoomInventoryDto
            {
                InventoryId = row?.InventoryId ?? 0,
                RoomTypeId = roomTypeId,
                RoomTypeName = room.Name,
                InventoryDate = d,
                TotalRooms = row?.TotalRooms ?? room.TotalRooms,
                AvailableRooms = row?.AvailableRooms ?? room.TotalRooms
            });
        }

        return result;
    }

    public async Task SetInventoryAsync(int roomTypeId, SetRoomInventoryRequestDto request)
    {
        if (request.AvailableRooms > request.TotalRooms)
            throw new BadRequestException("Available rooms cannot be more than total rooms.");

        if (await roomTypes.GetByIdAsync(roomTypeId) is null)
            throw new NotFoundException("Room type not found.");

        var row = await inventory.GetAsync(roomTypeId, request.InventoryDate);
        if (row is null)
        {
            await inventory.AddAsync(new RoomInventory
            {
                RoomTypeId = roomTypeId,
                InventoryDate = request.InventoryDate,
                TotalRooms = request.TotalRooms,
                AvailableRooms = request.AvailableRooms
            });
            return;
        }

        row.TotalRooms = request.TotalRooms;
        row.AvailableRooms = request.AvailableRooms;
        await inventory.SaveChangesAsync();
    }

    public async Task ReserveAsync(RoomType roomType, DateOnly checkIn, DateOnly checkOut, int quantity)
    {
        var rows = (await inventory.GetRangeAsync(new[] { roomType.RoomTypeId }, checkIn, checkOut.AddDays(-1)))
            .ToDictionary(r => r.InventoryDate);
        var created = new List<RoomInventory>();

        foreach (var night in Nights(checkIn, checkOut))
        {
            if (rows.TryGetValue(night, out var row))
            {
                if (row.AvailableRooms < quantity)
                    throw new ConflictException($"Not enough '{roomType.Name}' rooms available on {night:yyyy-MM-dd}.");
                row.AvailableRooms -= quantity;
            }
            else
            {
                if (roomType.TotalRooms < quantity)
                    throw new ConflictException($"Not enough '{roomType.Name}' rooms available on {night:yyyy-MM-dd}.");
                created.Add(new RoomInventory
                {
                    RoomTypeId = roomType.RoomTypeId,
                    InventoryDate = night,
                    TotalRooms = roomType.TotalRooms,
                    AvailableRooms = roomType.TotalRooms - quantity
                });
            }
        }

        if (created.Count > 0)
            await inventory.AddRangeAsync(created);
        await inventory.SaveChangesAsync();
    }

    public async Task ReleaseAsync(RoomType roomType, DateOnly checkIn, DateOnly checkOut, int quantity)
    {
        var rows = await inventory.GetRangeAsync(new[] { roomType.RoomTypeId }, checkIn, checkOut.AddDays(-1));
        foreach (var row in rows)
            row.AvailableRooms = Math.Min(row.TotalRooms, row.AvailableRooms + quantity);

        await inventory.SaveChangesAsync();
    }

    // ---------- helpers ----------

    private static void ValidateStay(DateOnly checkIn, DateOnly checkOut)
    {
        if (checkOut <= checkIn)
            throw new BadRequestException("Check-out date must be after check-in date.");
        if (checkOut.DayNumber - checkIn.DayNumber > MaxStayNights)
            throw new BadRequestException($"A stay cannot be longer than {MaxStayNights} nights.");
    }

    private static IEnumerable<DateOnly> Nights(DateOnly checkIn, DateOnly checkOut)
    {
        for (var d = checkIn; d < checkOut; d = d.AddDays(1))
            yield return d;
    }

    private async Task<Dictionary<(int, DateOnly), RoomInventory>> LoadRowsAsync(IEnumerable<RoomType> rooms, DateOnly checkIn, DateOnly checkOut)
    {
        var ids = rooms.Select(r => r.RoomTypeId).ToList();
        if (ids.Count == 0) return new();

        var rows = await inventory.GetRangeAsync(ids, checkIn, checkOut.AddDays(-1));
        return rows.ToDictionary(r => (r.RoomTypeId, r.InventoryDate));
    }

    private static int FreeOn(RoomType room, Dictionary<(int, DateOnly), RoomInventory> rows, DateOnly night) =>
        rows.TryGetValue((room.RoomTypeId, night), out var row) ? row.AvailableRooms : room.TotalRooms;
}
