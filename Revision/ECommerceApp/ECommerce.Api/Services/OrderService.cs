
using System.Data;
using ECommerce.Api.Data;
using ECommerce.Api.DTO.Orders;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ApplicationDbContext _context;

    public OrderService(
        IOrderRepository orderRepository,
        ApplicationDbContext context)
    {
        _orderRepository = orderRepository;
        _context = context;
    }

    public async Task<OrderResponseDto> CheckoutAsync(
        int userId,
        CheckoutRequestDto dto)
    {
        // Serializable isolation protects the checkout operation
        // from conflicting concurrent database changes.
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            // 1. Get the customer's cart and products.
            var cart = await _orderRepository
                .GetCartWithItemsAsync(userId);

            if (cart is null || !cart.CartItems.Any())
            {
                throw new InvalidOperationException(
                    "Your cart is empty.");
            }

            // 2. Validate cart items and product details.
            foreach (var cartItem in cart.CartItems)
            {
                if (cartItem.Quantity <= 0)
                {
                    throw new InvalidOperationException(
                        "Cart contains an invalid quantity.");
                }

                if (cartItem.Product is null ||
                    !cartItem.Product.IsActive)
                {
                    throw new InvalidOperationException(
                        "One or more products are unavailable.");
                }
            }

            // 3. Create the order and capture current prices.
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                OrderStatus = "Confirmed",
                DeliveryAddress = dto.DeliveryAddress
            };

            foreach (var cartItem in cart.CartItems)
            {
                var product = cartItem.Product;

                var subtotal =
                    product.Price * cartItem.Quantity;

                order.TotalAmount += subtotal;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.ProductId,
                    Product = product,
                    Quantity = cartItem.Quantity,
                    UnitPrice = product.Price
                });
            }

            // 4. Deduct stock atomically.
            foreach (var cartItem in cart.CartItems)
            {
                var productId = cartItem.ProductId;
                var quantity = cartItem.Quantity;

                var affectedRows = await _context.Products
                    .Where(p =>
                        p.ProductId == productId &&
                        p.IsActive &&
                        p.Stock >= quantity)
                    .ExecuteUpdateAsync(setters =>
                        setters.SetProperty(
                            p => p.Stock,
                            p => p.Stock - quantity));

                if (affectedRows == 0)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for product: " +
                        $"{cartItem.Product.ProductName}.");
                }
            }

            // 5. Simulate a successful payment.
            order.Payment = new Payment
            {
                PaymentMethod = dto.PaymentMethod,
                Amount = order.TotalAmount,
                PaymentStatus = "Successful",
                PaymentDate = DateTime.UtcNow
            };

            // 6. Add the order and clear the customer's cart.
            await _orderRepository.AddAsync(order);

            await _orderRepository.ClearCartAsync(userId);

            // Save all pending changes.
            await _orderRepository.SaveChangesAsync();

            // 7. Commit the transaction.
            await transaction.CommitAsync();

            return MapToResponse(order);
        }
        catch
        {
            // Undo database changes if checkout fails.
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<OrderResponseDto>> GetOrderHistoryAsync(
        int userId)
    {
        var orders = await _orderRepository.GetByUserIdAsync(userId);

        return orders.Select(MapToResponse).ToList();
    }

    public async Task<OrderResponseDto?> GetOrderByIdAsync(
        int orderId,
        int userId)
    {
        var order = await _orderRepository.GetByIdAsync(
            orderId,
            userId);

        return order is null ? null : MapToResponse(order);
    }

    public async Task<bool> CancelOrderAsync(
        int orderId,
        int userId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            var order = await _orderRepository.GetByIdAsync(
                orderId,
                userId);

            if (order is null)
            {
                return false;
            }

            // Only Pending or Confirmed orders can be cancelled.
            if (order.OrderStatus != "Pending" &&
                order.OrderStatus != "Confirmed")
            {
                return false;
            }

            // Restore stock for every ordered product.
            foreach (var item in order.OrderItems)
            {
                await _context.Products
                    .Where(p => p.ProductId == item.ProductId)
                    .ExecuteUpdateAsync(setters =>
                        setters.SetProperty(
                            p => p.Stock,
                            p => p.Stock + item.Quantity));
            }

            order.OrderStatus = "Cancelled";

            await _orderRepository.SaveChangesAsync();

            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static OrderResponseDto MapToResponse(Order order)
    {
        return new OrderResponseDto
        {
            OrderId = order.OrderId,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            OrderStatus = order.OrderStatus,
            DeliveryAddress = order.DeliveryAddress,

            Items = order.OrderItems.Select(item =>
                new OrderItemResponseDto
                {
                    OrderItemId = item.OrderItemId,
                    ProductId = item.ProductId,
                    ProductName = item.Product.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Subtotal = item.UnitPrice * item.Quantity
                }).ToList(),

            Payment = order.Payment is null
                ? null
                : new PaymentResponseDto
                {
                    PaymentId = order.Payment.PaymentId,
                    PaymentMethod = order.Payment.PaymentMethod,
                    Amount = order.Payment.Amount,
                    PaymentStatus = order.Payment.PaymentStatus,
                    PaymentDate = order.Payment.PaymentDate
                }
        };
    }
}
