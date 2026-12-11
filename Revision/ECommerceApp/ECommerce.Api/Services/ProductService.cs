
using ECommerce.Api.DTO.Products;
using ECommerce.Api.DTOs;
using ECommerce.Api.DTOs.Products;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<List<ProductResponseDto>> GetAllAsync()
    {
        var products = await _productRepository.GetAllAsync();

        return products.Select(p => MapToResponseDto(p)).ToList();
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return null;

        return MapToResponseDto(product);
    }

    public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
    {
        if (dto.Price <= 0)
            throw new ArgumentException("Price must be greater than zero.");

        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);

        if (category == null)
            throw new KeyNotFoundException("Category not found.");

        var product = new Product
        {
            ProductName = dto.ProductName,
            Description = dto.Description,
            Price = dto.Price,
            CategoryId = dto.CategoryId,
            Category = category,
            IsActive = true
        };

        await _productRepository.AddAsync(product);
        await _productRepository.SaveChangesAsync();

        return MapToResponseDto(product);
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
    {
        if (dto.Price <= 0)
            throw new ArgumentException("Price must be greater than zero.");

        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return false;

        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);

        if (category == null)
            throw new KeyNotFoundException("Category not found.");

        product.ProductName = dto.ProductName;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.CategoryId = dto.CategoryId;
        product.Category = category;
        product.IsActive = dto.IsActive;

        _productRepository.Update(product);
        await _productRepository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            return false;

        _productRepository.Delete(product);
        await _productRepository.SaveChangesAsync();

        return true;
    }

    public async Task<ProductSearchResponseDto> SearchAsync(
    ProductSearchDto searchDto)
    {
        // Validate search parameters
        if (searchDto.MinPrice.HasValue &&
            searchDto.MinPrice < 0)
        {
            throw new ArgumentException(
                "Minimum price cannot be negative.");
        }

        if (searchDto.MaxPrice.HasValue &&
            searchDto.MaxPrice < 0)
        {
            throw new ArgumentException(
                "Maximum price cannot be negative.");
        }

        if (searchDto.MinPrice.HasValue &&
            searchDto.MaxPrice.HasValue &&
            searchDto.MinPrice > searchDto.MaxPrice)
        {
            throw new ArgumentException(
                "Minimum price cannot exceed maximum price.");
        }

        // Retrieve products from repository
        var (products, totalCount) =
            await _productRepository.SearchAsync(searchDto);

        // Map entities to response DTOs
        return new ProductSearchResponseDto
        {
            Products = products
                .Select(p => MapToResponseDto(p))
                .ToList(),

            TotalCount = totalCount,
            PageNumber = searchDto.PageNumber,
            PageSize = searchDto.PageSize
        };
    }

    private static ProductResponseDto MapToResponseDto(Product product)
    {
        return new ProductResponseDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId,
            CategoryName = product.Category.CategoryName,
            IsActive = product.IsActive
        };
    }
}
