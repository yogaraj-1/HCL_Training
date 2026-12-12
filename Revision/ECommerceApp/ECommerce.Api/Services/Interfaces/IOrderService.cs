
using ECommerce.Api.DTO.Orders;

namespace ECommerce.Api.Services.Interfaces;

public interface IOrderService
{
    Task<OrderResponseDto> CheckoutAsync(
        int userId,
        CheckoutRequestDto dto);

    Task<List<OrderResponseDto>> GetOrderHistoryAsync(
        int userId);

    Task<OrderResponseDto?> GetOrderByIdAsync(
        int orderId,
        int userId);

    Task<bool> CancelOrderAsync(
        int orderId,
        int userId);
}
