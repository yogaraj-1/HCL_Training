
namespace ECommerce.Api.DTO.Orders;

public class PaymentResponseDto
{
    public int PaymentId { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string PaymentStatus { get; set; } = string.Empty;

    public DateTime? PaymentDate { get; set; }
}
