
using ECommerce.Api.Models;

namespace ECommerce.Api.Repositories.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(int userId);

    Task<CartItem?> GetCartItemAsync(
        int cartItemId,
        int userId);

    Task<Product?> GetProductAsync(int productId);

    Task AddCartAsync(Cart cart);

    Task AddCartItemAsync(CartItem cartItem);

    void RemoveCartItem(CartItem cartItem);

    Task SaveChangesAsync();
}
