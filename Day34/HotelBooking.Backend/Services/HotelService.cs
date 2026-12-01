using HotelBooking.DTOs;
using HotelBooking.Middleware;
using HotelBooking.Models;
using HotelBooking.Repositories.Interfaces;
using HotelBooking.Services.Interfaces;

namespace HotelBooking.Services;

public class HotelService(
    IHotelRepository hotels,
    IAmenityRepository amenities,
    IRoomInventoryService inventory) : IHotelService
{
    public async Task<List<HotelDto>> GetAllAsync(HotelSearchDto search, bool includeInactive)
    {
        var page = Math.Max(1, search.PageNumber);
        var size = Math.Clamp(search.PageSize, 1, 200);

        var hasDates = search.CheckInDate.HasValue && search.CheckOutDate.HasValue;
        if (hasDates && search.CheckOutDate!.Value <= search.CheckInDate!.Value)
            throw new BadRequestException("Check-out date must be after check-in date.");

        // Plain text/city/star search: page straight in the database.
        if (!hasDates && !search.Guests.HasValue)
        {
            var pageItems = await hotels.SearchAsync(search, includeInactive, (page - 1) * size, size);
            return pageItems.Select(Map).ToList();
        }

        // Availability search: keep hotels that have at least one active room type that
        // sleeps the guests and still has a free room on every night of the stay.
        var all = await hotels.SearchAsync(search, includeInactive, null, null);
        var guests = Math.Max(1, search.Guests ?? 1);

        var candidates = all
            .SelectMany(h => h.RoomTypes)
            .Where(r => r.IsActive && r.Capacity >= guests)
            .ToList();

        var free = hasDates
            ? await inventory.GetMinAvailabilityAsync(candidates, search.CheckInDate!.Value, search.CheckOutDate!.Value)
            : candidates.ToDictionary(r => r.RoomTypeId, r => r.TotalRooms);

        return all
            .Where(h => h.RoomTypes.Any(r => free.TryGetValue(r.RoomTypeId, out var n) && n > 0))
            .Skip((page - 1) * size)
            .Take(size)
            .Select(Map)
            .ToList();
    }

    public async Task<HotelDto> GetByIdAsync(int id, bool includeInactive)
    {
        var hotel = await hotels.GetByIdAsync(id);
        if (hotel is null || (!hotel.IsActive && !includeInactive))
            throw new NotFoundException("Hotel not found.");

        return Map(hotel);
    }

    public async Task<HotelDto> CreateAsync(HotelRequestDto request)
    {
        var hotel = new Hotel { IsActive = request.IsActive ?? true };
        await ApplyAsync(hotel, request);
        await hotels.AddAsync(hotel);
        return await GetByIdAsync(hotel.HotelId, includeInactive: true);
    }

    public async Task<HotelDto> UpdateAsync(int id, HotelRequestDto request)
    {
        var hotel = await hotels.GetByIdAsync(id) ?? throw new NotFoundException("Hotel not found.");

        if (request.IsActive.HasValue)
            hotel.IsActive = request.IsActive.Value;

        await ApplyAsync(hotel, request);
        await hotels.UpdateAsync(hotel);
        return Map(hotel);
    }

    public async Task DeleteAsync(int id)
    {
        var hotel = await hotels.GetByIdAsync(id) ?? throw new NotFoundException("Hotel not found.");

        if (await hotels.HasBookingsAsync(id))
            throw new ConflictException("This hotel has bookings and cannot be deleted. Mark it inactive instead.");

        await hotels.DeleteAsync(hotel);
    }

    public async Task UpdateAmenitiesAsync(int id, List<int> amenityIds)
    {
        var hotel = await hotels.GetByIdAsync(id) ?? throw new NotFoundException("Hotel not found.");
        await SyncAmenitiesAsync(hotel, amenityIds);
        await hotels.UpdateAsync(hotel);
    }

    // ---------- helpers ----------

    private async Task ApplyAsync(Hotel hotel, HotelRequestDto r)
    {
        hotel.Name = r.Name.Trim();
        hotel.Description = r.Description.Trim();
        hotel.Address = r.Address.Trim();
        hotel.City = r.City.Trim();
        hotel.State = r.State.Trim();
        hotel.Country = r.Country.Trim();
        hotel.StarRating = r.StarRating;
        hotel.ContactNumber = r.ContactNumber.Trim();

        // Replace the image list; the first url is the primary photo.
        hotel.Images.Clear();
        var urls = r.ImageUrls
            .Where(u => !string.IsNullOrWhiteSpace(u))
            .Select(u => u.Trim())
            .Distinct()
            .ToList();
        for (var i = 0; i < urls.Count; i++)
            hotel.Images.Add(new HotelImage { ImageUrl = urls[i], IsPrimary = i == 0 });

        await SyncAmenitiesAsync(hotel, r.AmenityIds);
    }

    private async Task SyncAmenitiesAsync(Hotel hotel, List<int> amenityIds)
    {
        var wanted = await amenities.GetByIdsAsync(amenityIds);
        if (wanted.Count != amenityIds.Distinct().Count())
            throw new BadRequestException("One or more selected amenities do not exist.");

        var wantedIds = wanted.Select(a => a.AmenityId).ToHashSet();

        // Diff instead of clear + re-add, so unchanged links keep their (composite) keys.
        foreach (var link in hotel.HotelAmenities.Where(x => !wantedIds.Contains(x.AmenityId)).ToList())
            hotel.HotelAmenities.Remove(link);

        var existingIds = hotel.HotelAmenities.Select(x => x.AmenityId).ToHashSet();
        foreach (var a in wanted.Where(a => !existingIds.Contains(a.AmenityId)))
            hotel.HotelAmenities.Add(new HotelAmenity { AmenityId = a.AmenityId, Amenity = a });
    }

    private static HotelDto Map(Hotel h) => new()
    {
        HotelId = h.HotelId,
        Name = h.Name,
        Description = h.Description,
        Address = h.Address,
        City = h.City,
        State = h.State,
        Country = h.Country,
        StarRating = h.StarRating,
        ContactNumber = h.ContactNumber,
        IsActive = h.IsActive,
        Images = h.Images
            .OrderByDescending(i => i.IsPrimary).ThenBy(i => i.HotelImageId)
            .Select(i => new HotelImageDto { HotelImageId = i.HotelImageId, ImageUrl = i.ImageUrl, IsPrimary = i.IsPrimary })
            .ToList(),
        Amenities = h.HotelAmenities.Select(x => x.Amenity.Name).OrderBy(n => n).ToList()
    };
}
