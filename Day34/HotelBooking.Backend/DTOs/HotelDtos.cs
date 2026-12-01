using System.ComponentModel.DataAnnotations;

namespace HotelBooking.DTOs;

public class HotelImageDto
{
    public int HotelImageId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
}

public class HotelDto
{
    public int HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int StarRating { get; set; }
    public string ContactNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public List<HotelImageDto> Images { get; set; } = new();
    public List<string> Amenities { get; set; } = new();
}

/// <summary>Query-string filters for GET /api/hotels.</summary>
public class HotelSearchDto
{
    public string? SearchTerm { get; set; }
    public string? City { get; set; }
    public int? StarRating { get; set; }
    public DateOnly? CheckInDate { get; set; }
    public DateOnly? CheckOutDate { get; set; }
    public int? Guests { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

public class HotelRequestDto
{
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Description { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string Address { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string State { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Country { get; set; } = string.Empty;

    [Range(1, 5)]
    public int StarRating { get; set; }

    [Required, StringLength(30)]
    public string ContactNumber { get; set; } = string.Empty;

    /// <summary>Only used on update; null keeps the current value.</summary>
    public bool? IsActive { get; set; }

    /// <summary>The first url becomes the primary image.</summary>
    public List<string> ImageUrls { get; set; } = new();

    public List<int> AmenityIds { get; set; } = new();
}

public class UpdateHotelAmenitiesDto
{
    public List<int> AmenityIds { get; set; } = new();
}
