using System.ComponentModel.DataAnnotations;

namespace HotelBooking.DTOs;

public class AmenityRequestDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}

public class AmenityDto
{
    public int AmenityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
