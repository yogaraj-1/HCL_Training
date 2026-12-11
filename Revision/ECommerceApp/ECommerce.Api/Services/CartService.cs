
using ECommerce.Api.DTO.Cart;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;

    public CartService(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task<CartResponseDto> GetCartAsync(int userId)
    {
        var cart = await GetOrCreateCartAsync(userId);

        return MapToResponseDto(cart);
    }

    public async Task<CartResponseDto> AddItemAsync(
        int userId,
        AddCartItemDto dto)
    {
        if (dto.Quantity <= 0)
            throw new ArgumentException(
                "Quantity must be greater than zero.");

        var product = await _cartRepository.GetProductAsync(
            dto.ProductId);

        if (product == null || !product.IsActive)
            throw new KeyNotFoundException(
                "Product not found or unavailable.");

        if (dto.Quantity > product.Stock)
            throw new ArgumentException(
                "Insufficient stock available.");

        var cart = await GetOrCreateCartAsync(userId);

        var existingItem = cart.CartItems.FirstOrDefault(
            ci => ci.ProductId == dto.ProductId);

        if (existingItem != null)
        {
            var newQuantity = existingItem.Quantity + dto.Quantity;

            if (newQuantity > product.Stock)
                throw new ArgumentException(
                    "Insufficient stock available.");

            existingItem.Quantity = newQuantity;
        }
        else
        {
            var cartItem = new CartItem
            {
                CartId = cart.CartId,
                ProductId = product.ProductId,
                Quantity = dto.Quantity
            };

            await _cartRepository.AddCartItemAsync(cartItem);
        }

        await _cartRepository.SaveChangesAsync();

        var updatedCart = await _cartRepository.GetByUserIdAsync(userId);

        return MapToResponseDto(updatedCart!);
    }

    public async Task<CartResponseDto> UpdateItemAsync(
        int userId,
        int cartItemId,
        UpdateCartItemDto dto)
    {
        if (dto.Quantity <= 0)
            throw new ArgumentException(
                "Quantity must be greater than zero.");

        var cartItem = await _cartRepository.GetCartItemAsync(
            cartItemId,
            userId);

        if (cartItem == null)
            throw new KeyNotFoundException(
                "Cart item not found.");

        if (!cartItem.Product.IsActive)
            throw new ArgumentException(
                "This product is currently unavailable.");

        if (dto.Quantity > cartItem.Product.Stock)
            throw new ArgumentException(
                "Insufficient stock available.");

        cartItem.Quantity = dto.Quantity;

        await _cartRepository.SaveChangesAsync();

        var updatedCart = await _cartRepository.GetByUserIdAsync(userId);

        return MapToResponseDto(updatedCart!);
    }

    public async Task<bool> RemoveItemAsync(
        int userId,
        int cartItemId)
    {
        var cartItem = await _cartRepository.GetCartItemAsync(
            cartItemId,
            userId);

        if (cartItem == null)
            return false;

        _cartRepository.RemoveCartItem(cartItem);

        await _cartRepository.SaveChangesAsync();

        return true;
    }

    private async Task<Cart> GetOrCreateCartAsync(int userId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);

        if (cart != null)
            return cart;

        cart = new Cart
        {
            UserId = userId
        };

        await _cartRepository.AddCartAsync(cart);

        await _cartRepository.SaveChangesAsync();

        return await _cartRepository.GetByUserIdAsync(userId)
            ?? throw new InvalidOperationException(
                "Unable to create cart.");
    }

    private static CartResponseDto MapToResponseDto(Cart cart)
    {
        var items = cart.CartItems.Select(ci =>
            new CartItemResponseDto
            {
                CartItemId = ci.CartItemId,
                ProductId = ci.ProductId,
                ProductName = ci.Product.ProductName,
                Price = ci.Product.Price,
                Quantity = ci.Quantity,
                Subtotal = ci.Product.Price * ci.Quantity
            }).ToList();

        return new CartResponseDto
        {
            CartId = cart.CartId,
            Items = items,
            TotalAmount = items.Sum(i => i.Subtotal)
        };
    }
}
