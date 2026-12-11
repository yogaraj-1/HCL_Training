
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTO.Cart;

public class AddCartItemDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Required]
    [Range(1, 100)]
    public int Quantity { get; set; }
}
