
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTO.Orders;

public class CheckoutRequestDto
{
    [Required]
    [StringLength(500, MinimumLength = 10)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required]
    [RegularExpression(
        "^(UPI|Card|Cash)$",
        ErrorMessage = "Payment method must be UPI, Card or Cash.")]
    public string PaymentMethod { get; set; } = string.Empty;
}
