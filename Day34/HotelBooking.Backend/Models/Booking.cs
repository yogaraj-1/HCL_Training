using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Models;

public class Booking
{
    public int BookingId { get; set; }

    [Required, MaxLength(30)]
    public string BookingReference { get; set; } = string.Empty;

    public int HotelId { get; set; }
    public Hotel Hotel { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public DateTime BookingDate { get; set; } = DateTime.UtcNow;

    public decimal TotalAmount { get; set; }
    public BookingStatus BookingStatus { get; set; } = BookingStatus.Pending;

    public ICollection<BookingItem> Items { get; set; } = new List<BookingItem>();
}
