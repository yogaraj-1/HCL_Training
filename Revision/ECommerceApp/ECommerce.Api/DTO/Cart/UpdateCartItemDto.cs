
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTO.Cart;

public class UpdateCartItemDto
{
    [Required]
    [Range(1, 100)]
    public int Quantity { get; set; }
}
