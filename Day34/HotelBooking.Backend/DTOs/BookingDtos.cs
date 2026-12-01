using System.ComponentModel.DataAnnotations;

namespace HotelBooking.DTOs;

public class BookingItemDto
{
    public int BookingItemId { get; set; }
    public int RoomTypeId { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal PricePerNight { get; set; }
    public decimal SubTotal { get; set; }
}

public class BookingDto
{
    public int BookingId { get; set; }
    public string BookingReference { get; set; } = string.Empty;
    public int HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public DateTime BookingDate { get; set; }
    public decimal TotalAmount { get; set; }
    /// <summary>"Pending", "Confirmed", "Cancelled" or "Completed".</summary>
    public string BookingStatus { get; set; } = string.Empty;
    public List<BookingItemDto> Items { get; set; } = new();
}

public class CreateBookingItemDto
{
    [Range(1, int.MaxValue)]
    public int RoomTypeId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; }
}

public class CreateBookingRequestDto
{
    [Range(1, int.MaxValue)]
    public int HotelId { get; set; }

    [Required]
    public DateOnly CheckInDate { get; set; }

    [Required]
    public DateOnly CheckOutDate { get; set; }

    [Required, MinLength(1, ErrorMessage = "Select at least one room.")]
    public List<CreateBookingItemDto> Items { get; set; } = new();
}

public class UpdateBookingStatusDto
{
    /// <summary>Numeric BookingStatus value (0=Pending, 1=Confirmed, 2=Cancelled, 3=Completed).</summary>
    public int Status { get; set; }
}
