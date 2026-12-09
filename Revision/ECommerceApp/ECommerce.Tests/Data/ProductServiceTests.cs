
using ECommerce.Api.DTOs.Products;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using Moq;
using Xunit;

namespace ECommerce.Tests.Data;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _mockProductRepository;
    private readonly Mock<ICategoryRepository> _mockCategoryRepository;
    private readonly ProductService _productService;

    public ProductServiceTests()
    {
        _mockProductRepository = new Mock<IProductRepository>();
        _mockCategoryRepository = new Mock<ICategoryRepository>();

        _productService = new ProductService(
            _mockProductRepository.Object,
            _mockCategoryRepository.Object
        );
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllProducts()
    {
        // Arrange
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        var products = new List<Product>
        {
            new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = 55000,
                CategoryId = 1,
                Category = category
            }
        };

        _mockProductRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(products);

        // Act
        var result = await _productService.GetAllAsync();

        // Assert
        Assert.Single(result);
        Assert.Equal("Laptop", result[0].ProductName);
        Assert.Equal("Electronics", result[0].CategoryName);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateProduct()
    {
        // Arrange
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        var dto = new CreateProductDto
        {
            ProductName = "Laptop",
            Description = "HP Laptop",
            Price = 55000,
            CategoryId = 1
        };

        _mockCategoryRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        _mockProductRepository
            .Setup(r => r.AddAsync(It.IsAny<Product>()))
            .Returns(Task.CompletedTask);

        _mockProductRepository
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _productService.CreateAsync(dto);

        // Assert
        Assert.Equal("Laptop", result.ProductName);
        Assert.Equal(55000, result.Price);
        Assert.Equal("Electronics", result.CategoryName);

        _mockProductRepository.Verify(
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Once
        );

        _mockProductRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Once
        );
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenPriceIsInvalid()
    {
        // Arrange
        var dto = new CreateProductDto
        {
            ProductName = "Laptop",
            Price = -100,
            CategoryId = 1
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _productService.CreateAsync(dto)
        );
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenCategoryDoesNotExist()
    {
        // Arrange
        var dto = new CreateProductDto
        {
            ProductName = "Laptop",
            Price = 55000,
            CategoryId = 9999
        };

        _mockCategoryRepository
            .Setup(r => r.GetByIdAsync(9999))
            .ReturnsAsync((Category?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _productService.CreateAsync(dto)
        );
    }
}
