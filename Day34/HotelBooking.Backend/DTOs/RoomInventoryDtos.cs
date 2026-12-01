using System.ComponentModel.DataAnnotations;

namespace HotelBooking.DTOs;

public class RoomAvailabilityDateDto
{
    public DateOnly Date { get; set; }
    public int AvailableRooms { get; set; }
}

public class RoomAvailabilityDto
{
    public int RoomTypeId { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public int Capacity { get; set; }
    /// <summary>Rooms that are free for every night of the stay (minimum over the nights).</summary>
    public int AvailableRooms { get; set; }
    public List<RoomAvailabilityDateDto> DailyAvailability { get; set; } = new();
}

public class RoomInventoryDto
{
    /// <summary>0 when the date has no stored override yet (defaults apply).</summary>
    public int InventoryId { get; set; }
    public int RoomTypeId { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public DateOnly InventoryDate { get; set; }
    public int TotalRooms { get; set; }
    public int AvailableRooms { get; set; }
}

public class SetRoomInventoryRequestDto
{
    [Required]
    public DateOnly InventoryDate { get; set; }

    [Range(0, 10000)]
    public int TotalRooms { get; set; }

    [Range(0, 10000)]
    public int AvailableRooms { get; set; }
}
