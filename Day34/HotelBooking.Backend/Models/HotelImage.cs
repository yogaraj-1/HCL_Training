using System.ComponentModel.DataAnnotations;

namespace HotelBooking.Models;

public class HotelImage
{
    public int HotelImageId { get; set; }
    public int HotelId { get; set; }
    public Hotel Hotel { get; set; } = null!;

    [Required, MaxLength(1000)]
    public string ImageUrl { get; set; } = string.Empty;

    public bool IsPrimary { get; set; }
}
