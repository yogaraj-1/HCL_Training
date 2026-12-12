
using ECommerce.Api.Data;
using ECommerce.Api.DTO.Orders;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace ECommerce.Tests.Services;

public class OrderServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ApplicationDbContext _context;
    private readonly OrderService _orderService;

    public OrderServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        IOrderRepository repository = new OrderRepository(_context);

        _orderService = new OrderService(repository, _context);
    }

    // Test 1: Successful checkout
    [Fact]
    public async Task CheckoutAsync_ShouldCreateOrderSuccessfully()
    {
        // Arrange
        var data = await SeedCartAsync();

        var dto = CreateCheckoutDto();

        // Act
        var result = await _orderService.CheckoutAsync(
            data.UserId,
            dto);

        // Assert
        Assert.True(result.OrderId > 0);
        Assert.Equal(200, result.TotalAmount);
        Assert.Equal("Confirmed", result.OrderStatus);
        Assert.Single(result.Items);

        Assert.Equal("Laptop", result.Items[0].ProductName);
        Assert.Equal(2, result.Items[0].Quantity);
        Assert.Equal(100, result.Items[0].UnitPrice);
        Assert.Equal(200, result.Items[0].Subtotal);

        Assert.NotNull(result.Payment);
        Assert.Equal("Successful", result.Payment.PaymentStatus);

        // ExecuteUpdateAsync bypasses EF Core's change tracker.
        // Clear it before checking the actual database stock.
        _context.ChangeTracker.Clear();

        var product = await _context.Products
            .FindAsync(data.ProductId);

        Assert.Equal(8, product!.Stock);

        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .FirstAsync(c => c.UserId == data.UserId);

        Assert.Empty(cart.CartItems);
    }

    // Test 2: Empty cart
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenCartIsEmpty()
    {
        // Arrange
        var data = await SeedCartAsync(
            quantity: 0,
            addCartItem: false);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.CheckoutAsync(
                data.UserId,
                CreateCheckoutDto()));
    }

    // Test 3: Invalid cart quantity
    [Fact]
    public async Task CheckoutAsync_ShouldRejectInvalidQuantity()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 100,
            Stock = 10,
            IsActive = true
        };

        var cart = new Cart
        {
            UserId = 1,
            CartItems =
            [
                new CartItem
                {
                    ProductId = 1,
                    Quantity = 0,
                    Product = product
                }
            ]
        };

        var mockRepository = new Mock<IOrderRepository>();

        mockRepository
            .Setup(r => r.GetCartWithItemsAsync(1))
            .ReturnsAsync(cart);

        var service = new OrderService(
            mockRepository.Object,
            _context);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CheckoutAsync(
                1,
                CreateCheckoutDto()));
    }

    // Test 4: Insufficient stock
    [Fact]
    public async Task CheckoutAsync_ShouldThrowException_WhenStockIsInsufficient()
    {
        // Arrange
        var data = await SeedCartAsync(
            stock: 1,
            quantity: 2);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.CheckoutAsync(
                data.UserId,
                CreateCheckoutDto()));

        _context.ChangeTracker.Clear();

        var product = await _context.Products
            .FindAsync(data.ProductId);

        Assert.Equal(1, product!.Stock);

        Assert.Empty(await _context.Orders.ToListAsync());
    }

    // Test 5: Order history
    [Fact]
    public async Task GetOrderHistoryAsync_ShouldReturnCustomerOrders()
    {
        // Arrange
        var data = await SeedCartAsync();

        var order = await _orderService.CheckoutAsync(
            data.UserId,
            CreateCheckoutDto());

        // Act
        var result = await _orderService.GetOrderHistoryAsync(
            data.UserId);

        // Assert
        Assert.Single(result);
        Assert.Equal(order.OrderId, result[0].OrderId);
        Assert.Equal(200, result[0].TotalAmount);
    }

    // Test 6: Order ownership
    [Fact]
    public async Task GetOrderByIdAsync_ShouldReturnNull_ForAnotherCustomer()
    {
        // Arrange
        var data = await SeedCartAsync();

        var order = await _orderService.CheckoutAsync(
            data.UserId,
            CreateCheckoutDto());

        var anotherUser = new User
        {
            Name = "Another Customer",
            Email = "another@example.com",
            PasswordHash = "test-hash",
            Role = "Customer"
        };

        _context.Users.Add(anotherUser);
        await _context.SaveChangesAsync();

        // Act
        var result = await _orderService.GetOrderByIdAsync(
            order.OrderId,
            anotherUser.UserId);

        // Assert
        Assert.Null(result);
    }

    // Test 7: Successful cancellation
    [Fact]
    public async Task CancelOrderAsync_ShouldRestoreStock()
    {
        // Arrange
        var data = await SeedCartAsync();

        var order = await _orderService.CheckoutAsync(
            data.UserId,
            CreateCheckoutDto());

        // Act
        var result = await _orderService.CancelOrderAsync(
            order.OrderId,
            data.UserId);

        // Assert
        Assert.True(result);

        _context.ChangeTracker.Clear();

        var product = await _context.Products
            .FindAsync(data.ProductId);

        Assert.Equal(10, product!.Stock);

        var cancelledOrder = await _context.Orders
            .FindAsync(order.OrderId);

        Assert.Equal("Cancelled", cancelledOrder!.OrderStatus);
    }

    // Test 8: Cannot cancel shipped order
    [Fact]
    public async Task CancelOrderAsync_ShouldRejectShippedOrder()
    {
        // Arrange
        var data = await SeedCartAsync();

        var order = await _orderService.CheckoutAsync(
            data.UserId,
            CreateCheckoutDto());

        var existingOrder = await _context.Orders
            .FindAsync(order.OrderId);

        existingOrder!.OrderStatus = "Shipped";

        await _context.SaveChangesAsync();

        // Act
        var result = await _orderService.CancelOrderAsync(
            order.OrderId,
            data.UserId);

        // Assert
        Assert.False(result);

        // Read the actual database stock, not a tracked Product.
        _context.ChangeTracker.Clear();

        var product = await _context.Products
            .FindAsync(data.ProductId);

        Assert.Equal(8, product!.Stock);
    }

    // Test 9: Transaction rollback
    [Fact]
    public async Task CheckoutAsync_ShouldRollback_WhenPaymentMethodIsInvalid()
    {
        // Arrange
        var data = await SeedCartAsync();

        var invalidDto = new CheckoutRequestDto
        {
            DeliveryAddress = "Madurai, Tamil Nadu, India",
            PaymentMethod = "Invalid"
        };

        // Act
        await Assert.ThrowsAsync<DbUpdateException>(
            () => _orderService.CheckoutAsync(
                data.UserId,
                invalidDto));

        _context.ChangeTracker.Clear();

        // Assert stock was restored by rollback.
        var product = await _context.Products
            .FindAsync(data.ProductId);

        Assert.Equal(10, product!.Stock);

        // Assert no order was committed.
        Assert.Empty(await _context.Orders.ToListAsync());

        // Assert cart items were not permanently deleted.
        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .FirstAsync(c => c.UserId == data.UserId);

        Assert.Single(cart.CartItems);
    }

    private async Task<(int UserId, int ProductId)> SeedCartAsync(
        int stock = 10,
        int quantity = 2,
        bool addCartItem = true)
    {
        var user = new User
        {
            Name = "Test Customer",
            Email = $"customer{Guid.NewGuid():N}@example.com",
            PasswordHash = "test-hash",
            Role = "Customer",
            IsActive = true
        };

        var category = new Category
        {
            CategoryName = $"Electronics{Guid.NewGuid():N}",
            IsActive = true
        };

        var product = new Product
        {
            ProductName = "Laptop",
            Price = 100,
            Stock = stock,
            IsActive = true,
            Category = category
        };

        var cart = new Cart
        {
            User = user
        };

        if (addCartItem)
        {
            cart.CartItems.Add(new CartItem
            {
                Product = product,
                Quantity = quantity
            });
        }

        _context.Carts.Add(cart);

        await _context.SaveChangesAsync();

        return (user.UserId, product.ProductId);
    }

    private static CheckoutRequestDto CreateCheckoutDto()
    {
        return new CheckoutRequestDto
        {
            DeliveryAddress = "Madurai, Tamil Nadu, India",
            PaymentMethod = "UPI"
        };
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}
