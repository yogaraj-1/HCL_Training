namespace HotelBooking.Models;

/// <summary>Numeric values match BOOKING_STATUSES in the Angular app (Pending=0 ... Completed=3).</summary>
public enum BookingStatus
{
    Pending = 0,
    Confirmed = 1,
    Cancelled = 2,
    Completed = 3
}
