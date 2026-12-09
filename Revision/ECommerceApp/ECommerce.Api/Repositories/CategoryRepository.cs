using ECommerce.Api.Data;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _context;

    public CategoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // Get all categories
    public async Task<List<Category>> GetAllAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    // Get category by ID
    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _context.Categories.FindAsync(id);
    }

    // Check whether category name already exists
    public async Task<bool> ExistsByNameAsync(string categoryName)
    {
        return await _context.Categories
            .AnyAsync(c => c.CategoryName == categoryName);
    }

    // Add a new category
    public async Task AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
    }

    // Update an existing category
    public void Update(Category category)
    {
        _context.Categories.Update(category);
    }

    // Delete a category
    public void Delete(Category category)
    {
        _context.Categories.Remove(category);
    }

    // Save changes to database
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}