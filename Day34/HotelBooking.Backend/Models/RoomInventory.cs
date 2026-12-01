using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Models;

/// <summary>
/// Per-night stock for a room type. A missing row means "no override": the room type's
/// TotalRooms are all available for that night.
/// </summary>
public class RoomInventory
{
    [Key]
    public int InventoryId { get; set; }

    public int RoomTypeId { get; set; }
    public RoomType RoomType { get; set; } = null!;

    public DateOnly InventoryDate { get; set; }
    public int TotalRooms { get; set; }
    public int AvailableRooms { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
