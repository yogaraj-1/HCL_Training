namespace HotelBooking.Models;

public class BookingItem
{
    public int BookingItemId { get; set; }

    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;

    public int RoomTypeId { get; set; }
    public RoomType RoomType { get; set; } = null!;

    public int Quantity { get; set; }
    public decimal PricePerNight { get; set; }
    public decimal SubTotal { get; set; }
}
