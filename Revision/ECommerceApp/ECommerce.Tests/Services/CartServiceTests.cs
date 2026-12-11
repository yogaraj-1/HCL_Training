
using ECommerce.Api.DTO.Cart;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using Moq;
using Xunit;

namespace ECommerce.Tests.Data;

public class CartServiceTests
{
    private readonly Mock<ICartRepository> _mockCartRepository;
    private readonly CartService _cartService;

    public CartServiceTests()
    {
        _mockCartRepository = new Mock<ICartRepository>();

        _cartService = new CartService(
            _mockCartRepository.Object
        );
    }

    private static Product CreateProduct()
    {
        return new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 55000,
            Stock = 10,
            IsActive = true
        };
    }

    private static Cart CreateCart()
    {
        var product = CreateProduct();

        var cart = new Cart
        {
            CartId = 1,
            UserId = 1
        };

        cart.CartItems.Add(new CartItem
        {
            CartItemId = 1,
            CartId = 1,
            ProductId = 1,
            Quantity = 2,
            Cart = cart,
            Product = product
        });

        return cart;
    }

    [Fact]
    public async Task GetCartAsync_ShouldReturnCartWithTotal()
    {
        // Arrange
        var cart = CreateCart();

        _mockCartRepository
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        // Act
        var result = await _cartService.GetCartAsync(1);

        // Assert
        Assert.Equal(1, result.CartId);
        Assert.Single(result.Items);
        Assert.Equal("Laptop", result.Items[0].ProductName);
        Assert.Equal(2, result.Items[0].Quantity);
        Assert.Equal(110000, result.TotalAmount);
    }

    [Fact]
    public async Task AddItemAsync_ShouldIncreaseExistingProductQuantity()
    {
        // Arrange
        var cart = CreateCart();
        var product = CreateProduct();

        var dto = new AddCartItemDto
        {
            ProductId = 1,
            Quantity = 3
        };

        _mockCartRepository
            .Setup(r => r.GetProductAsync(1))
            .ReturnsAsync(product);

        _mockCartRepository
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        _mockCartRepository
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _cartService.AddItemAsync(1, dto);

        // Assert
        Assert.Equal(5, cart.CartItems.First().Quantity);
        Assert.Equal(275000, result.TotalAmount);

        _mockCartRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Once
        );

        _mockCartRepository.Verify(
            r => r.AddCartItemAsync(It.IsAny<CartItem>()),
            Times.Never
        );
    }

    [Fact]
    public async Task AddItemAsync_ShouldThrowException_WhenQuantityIsInvalid()
    {
        // Arrange
        var dto = new AddCartItemDto
        {
            ProductId = 1,
            Quantity = 0
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _cartService.AddItemAsync(1, dto)
        );

        _mockCartRepository.Verify(
            r => r.GetProductAsync(It.IsAny<int>()),
            Times.Never
        );
    }

    [Fact]
    public async Task AddItemAsync_ShouldThrowException_WhenStockIsInsufficient()
    {
        // Arrange
        var product = CreateProduct();

        product.Stock = 2;

        var dto = new AddCartItemDto
        {
            ProductId = 1,
            Quantity = 5
        };

        _mockCartRepository
            .Setup(r => r.GetProductAsync(1))
            .ReturnsAsync(product);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _cartService.AddItemAsync(1, dto)
        );

        _mockCartRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Never
        );
    }

    [Fact]
    public async Task UpdateItemAsync_ShouldUpdateQuantity()
    {
        // Arrange
        var cart = CreateCart();
        var cartItem = cart.CartItems.First();

        _mockCartRepository
            .Setup(r => r.GetCartItemAsync(1, 1))
            .ReturnsAsync(cartItem);

        _mockCartRepository
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        _mockCartRepository
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var dto = new UpdateCartItemDto
        {
            Quantity = 4
        };

        // Act
        var result = await _cartService.UpdateItemAsync(
            1,
            1,
            dto
        );

        // Assert
        Assert.Equal(4, cartItem.Quantity);
        Assert.Equal(220000, result.TotalAmount);

        _mockCartRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Once
        );
    }

    [Fact]
    public async Task RemoveItemAsync_ShouldRemoveCartItem()
    {
        // Arrange
        var cartItem = CreateCart().CartItems.First();

        _mockCartRepository
            .Setup(r => r.GetCartItemAsync(1, 1))
            .ReturnsAsync(cartItem);

        _mockCartRepository
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _cartService.RemoveItemAsync(1, 1);

        // Assert
        Assert.True(result);

        _mockCartRepository.Verify(
            r => r.RemoveCartItem(cartItem),
            Times.Once
        );

        _mockCartRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Once
        );
    }

    [Fact]
    public async Task RemoveItemAsync_ShouldReturnFalse_WhenItemDoesNotExist()
    {
        // Arrange
        _mockCartRepository
            .Setup(r => r.GetCartItemAsync(999, 1))
            .ReturnsAsync((CartItem?)null);

        // Act
        var result = await _cartService.RemoveItemAsync(1, 999);

        // Assert
        Assert.False(result);

        _mockCartRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Never
        );
    }

    [Fact]
    public async Task AddItemAsync_ShouldThrowException_WhenProductIsInactive()
    {
        var product = CreateProduct();
        product.IsActive = false;

        _mockCartRepository
            .Setup(r => r.GetProductAsync(1))
            .ReturnsAsync(product);

        var dto = new AddCartItemDto
        {
            ProductId = 1,
            Quantity = 1
        };

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _cartService.AddItemAsync(1, dto)
        );

        _mockCartRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Never
        );
    }

    [Fact]
    public async Task AddItemAsync_ShouldThrowException_WhenProductDoesNotExist()
    {
        _mockCartRepository
            .Setup(r => r.GetProductAsync(999))
            .ReturnsAsync((Product?)null);

        var dto = new AddCartItemDto
        {
            ProductId = 999,
            Quantity = 1
        };

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _cartService.AddItemAsync(1, dto)
        );
    }

    [Fact]
    public async Task AddItemAsync_ShouldThrowException_WhenExistingQuantityExceedsStock()
    {
        var cart = CreateCart();
        var product = CreateProduct();

        product.Stock = 3;

        var dto = new AddCartItemDto
        {
            ProductId = 1,
            Quantity = 2
        };

        _mockCartRepository
            .Setup(r => r.GetProductAsync(1))
            .ReturnsAsync(product);

        _mockCartRepository
            .Setup(r => r.GetByUserIdAsync(1))
            .ReturnsAsync(cart);

        await Assert.ThrowsAsync<ArgumentException>(
            () => _cartService.AddItemAsync(1, dto)
        );

        Assert.Equal(2, cart.CartItems.First().Quantity);
    }

    [Fact]
    public async Task UpdateItemAsync_ShouldThrowException_WhenStockIsInsufficient()
    {
        var cart = CreateCart();
        var cartItem = cart.CartItems.First();

        cartItem.Product.Stock = 2;

        _mockCartRepository
            .Setup(r => r.GetCartItemAsync(1, 1))
            .ReturnsAsync(cartItem);

        var dto = new UpdateCartItemDto
        {
            Quantity = 5
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _cartService.UpdateItemAsync(1, 1, dto)
        );

        _mockCartRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Never
        );
    }

    [Fact]
    public async Task UpdateItemAsync_ShouldThrowException_WhenQuantityIsInvalid()
    {
        var dto = new UpdateCartItemDto
        {
            Quantity = 0
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _cartService.UpdateItemAsync(1, 1, dto)
        );

        _mockCartRepository.Verify(
            r => r.GetCartItemAsync(It.IsAny<int>(), It.IsAny<int>()),
            Times.Never
        );
    }

    [Fact]
    public async Task UpdateItemAsync_ShouldThrowException_WhenCartItemDoesNotBelongToUser()
    {
        _mockCartRepository
            .Setup(r => r.GetCartItemAsync(1, 2))
            .ReturnsAsync((CartItem?)null);

        var dto = new UpdateCartItemDto
        {
            Quantity = 3
        };

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _cartService.UpdateItemAsync(2, 1, dto)
        );
    }
}
