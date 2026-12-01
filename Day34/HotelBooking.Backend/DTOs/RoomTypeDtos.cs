using System.ComponentModel.DataAnnotations;

namespace HotelBooking.DTOs;

public class RoomTypeDto
{
    public int RoomTypeId { get; set; }
    public int HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PricePerNight { get; set; }
    public int Capacity { get; set; }
    public int TotalRooms { get; set; }
    public bool IsActive { get; set; }
    public List<string> Amenities { get; set; } = new();
}

public class RoomTypeRequestDto
{
    /// <summary>Required on create, ignored on update.</summary>
    public int? HotelId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(0.01, 1000000)]
    public decimal PricePerNight { get; set; }

    [Range(1, 20)]
    public int Capacity { get; set; }

    [Range(1, 10000)]
    public int TotalRooms { get; set; }

    /// <summary>Only used on update; null keeps the current value.</summary>
    public bool? IsActive { get; set; }

    public List<int> AmenityIds { get; set; } = new();
}
