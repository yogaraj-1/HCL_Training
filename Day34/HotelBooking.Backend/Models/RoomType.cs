using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Models;

public class RoomType
{
    public int RoomTypeId { get; set; }

    public int HotelId { get; set; }
    public Hotel Hotel { get; set; } = null!;

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public decimal PricePerNight { get; set; }
    public int Capacity { get; set; }
    public int TotalRooms { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<RoomTypeAmenity> RoomTypeAmenities { get; set; } = new List<RoomTypeAmenity>();
    public ICollection<RoomInventory> Inventory { get; set; } = new List<RoomInventory>();
    public ICollection<BookingItem> BookingItems { get; set; } = new List<BookingItem>();
}
