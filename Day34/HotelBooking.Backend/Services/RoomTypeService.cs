using HotelBooking.DTOs;
using HotelBooking.Middleware;
using HotelBooking.Models;
using HotelBooking.Repositories.Interfaces;
using HotelBooking.Services.Interfaces;

namespace HotelBooking.Services;

public class RoomTypeService(
    IRoomTypeRepository roomTypes,
    IHotelRepository hotels,
    IAmenityRepository amenities,
    IRoomInventoryRepository inventory) : IRoomTypeService
{
    public async Task<List<RoomTypeDto>> GetByHotelAsync(int hotelId, bool includeInactive)
    {
        if (!await hotels.ExistsAsync(hotelId))
            throw new NotFoundException("Hotel not found.");

        return (await roomTypes.GetByHotelAsync(hotelId, includeInactive)).Select(Map).ToList();
    }

    public async Task<RoomTypeDto> GetByIdAsync(int id, bool includeInactive)
    {
        var roomType = await roomTypes.GetByIdAsync(id);
        if (roomType is null || (!roomType.IsActive && !includeInactive))
            throw new NotFoundException("Room type not found.");

        return Map(roomType);
    }

    public async Task<RoomTypeDto> CreateAsync(RoomTypeRequestDto request)
    {
        if (request.HotelId is null)
            throw new BadRequestException("HotelId is required.");
        if (!await hotels.ExistsAsync(request.HotelId.Value))
            throw new NotFoundException("Hotel not found.");

        var roomType = new RoomType
        {
            HotelId = request.HotelId.Value,
            IsActive = request.IsActive ?? true
        };
        Apply(roomType, request);
        await SyncAmenitiesAsync(roomType, request.AmenityIds);

        await roomTypes.AddAsync(roomType);
        return await GetByIdAsync(roomType.RoomTypeId, includeInactive: true);
    }

    public async Task<RoomTypeDto> UpdateAsync(int id, RoomTypeRequestDto request)
    {
        var roomType = await roomTypes.GetByIdAsync(id) ?? throw new NotFoundException("Room type not found.");

        var delta = request.TotalRooms - roomType.TotalRooms;

        if (request.IsActive.HasValue)
            roomType.IsActive = request.IsActive.Value;

        Apply(roomType, request);
        await SyncAmenitiesAsync(roomType, request.AmenityIds);

        // Keep already-stored future nights in step with the new room count.
        if (delta != 0)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var rows = await inventory.GetRangeAsync(new[] { id }, today, today.AddYears(2));
            foreach (var row in rows)
            {
                row.TotalRooms = Math.Max(0, row.TotalRooms + delta);
                row.AvailableRooms = Math.Clamp(row.AvailableRooms + delta, 0, row.TotalRooms);
            }
        }

        await roomTypes.UpdateAsync(roomType);
        return Map(roomType);
    }

    public async Task DeleteAsync(int id)
    {
        var roomType = await roomTypes.GetByIdAsync(id) ?? throw new NotFoundException("Room type not found.");

        if (await roomTypes.HasBookingsAsync(id))
            throw new ConflictException("This room type has bookings and cannot be deleted. Mark it inactive instead.");

        await roomTypes.DeleteAsync(roomType);
    }

    // ---------- helpers ----------

    private static void Apply(RoomType roomType, RoomTypeRequestDto r)
    {
        roomType.Name = r.Name.Trim();
        roomType.Description = r.Description?.Trim();
        roomType.PricePerNight = r.PricePerNight;
        roomType.Capacity = r.Capacity;
        roomType.TotalRooms = r.TotalRooms;
    }

    private async Task SyncAmenitiesAsync(RoomType roomType, List<int> amenityIds)
    {
        var wanted = await amenities.GetByIdsAsync(amenityIds);
        if (wanted.Count != amenityIds.Distinct().Count())
            throw new BadRequestException("One or more selected amenities do not exist.");

        var wantedIds = wanted.Select(a => a.AmenityId).ToHashSet();

        foreach (var link in roomType.RoomTypeAmenities.Where(x => !wantedIds.Contains(x.AmenityId)).ToList())
            roomType.RoomTypeAmenities.Remove(link);

        var existingIds = roomType.RoomTypeAmenities.Select(x => x.AmenityId).ToHashSet();
        foreach (var a in wanted.Where(a => !existingIds.Contains(a.AmenityId)))
            roomType.RoomTypeAmenities.Add(new RoomTypeAmenity { AmenityId = a.AmenityId, Amenity = a });
    }

    private static RoomTypeDto Map(RoomType r) => new()
    {
        RoomTypeId = r.RoomTypeId,
        HotelId = r.HotelId,
        HotelName = r.Hotel?.Name ?? string.Empty,
        Name = r.Name,
        Description = r.Description,
        PricePerNight = r.PricePerNight,
        Capacity = r.Capacity,
        TotalRooms = r.TotalRooms,
        IsActive = r.IsActive,
        Amenities = r.RoomTypeAmenities.Select(x => x.Amenity.Name).OrderBy(n => n).ToList()
    };
}
