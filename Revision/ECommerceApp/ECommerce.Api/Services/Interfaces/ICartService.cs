
using ECommerce.Api.DTO.Cart;

namespace ECommerce.Api.Services.Interfaces;

public interface ICartService
{
    Task<CartResponseDto> GetCartAsync(int userId);

    Task<CartResponseDto> AddItemAsync(
        int userId,
        AddCartItemDto dto);

    Task<CartResponseDto> UpdateItemAsync(
        int userId,
        int cartItemId,
        UpdateCartItemDto dto);

    Task<bool> RemoveItemAsync(
        int userId,
        int cartItemId);
}
