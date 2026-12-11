
using ECommerce.Api.Data;
using ECommerce.Api.DTO.Products;
using ECommerce.Api.DTOs;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == id);
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
    }

    public void Delete(Product product)
    {
        _context.Products.Remove(product);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<(List<Product> Products, int TotalCount)> SearchAsync(
    ProductSearchDto searchDto)
    {
        // Start with the products query
        var query = _context.Products
            .Include(p => p.Category)
            .AsQueryable();

        query = query.Where(p => p.IsActive);
        // 1. Keyword search
        if (!string.IsNullOrWhiteSpace(searchDto.Search))
        {
            query = query.Where(p =>
                p.ProductName.Contains(searchDto.Search));
        }

        // 2. Category filtering
        if (searchDto.CategoryId.HasValue)
        {
            query = query.Where(p =>
                p.CategoryId == searchDto.CategoryId.Value);
        }

        // 3. Minimum price filtering
        if (searchDto.MinPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price >= searchDto.MinPrice.Value);
        }

        // 4. Maximum price filtering
        if (searchDto.MaxPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price <= searchDto.MaxPrice.Value);
        }

        // 5. Get total count before pagination
        var totalCount = await query.CountAsync();

        // 6. Sorting
        query = searchDto.SortBy.ToLower() switch
        {
            "price" => searchDto.SortOrder.ToLower() == "desc"
                ? query.OrderByDescending(p => p.Price)
                : query.OrderBy(p => p.Price),

            "productname" => searchDto.SortOrder.ToLower() == "desc"
                ? query.OrderByDescending(p => p.ProductName)
                : query.OrderBy(p => p.ProductName),

            _ => query.OrderBy(p => p.ProductId)
        };

        // 7. Pagination
        var products = await query
            .Skip((searchDto.PageNumber - 1) * searchDto.PageSize)
            .Take(searchDto.PageSize)
            .ToListAsync();

        // 8. Return response
        return (products, totalCount);
    }
}
