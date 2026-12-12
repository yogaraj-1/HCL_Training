
using ECommerce.Api.Models;

namespace ECommerce.Api.Repositories.Interfaces;

public interface IOrderRepository
{
    Task<Cart?> GetCartWithItemsAsync(int userId);

    Task<Order?> GetByIdAsync(int orderId, int userId);

    Task<List<Order>> GetByUserIdAsync(int userId);

    Task AddAsync(Order order);

    Task ClearCartAsync(int userId);

    Task SaveChangesAsync();
}
