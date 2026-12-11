
using ECommerce.Api.DTOs;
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
    [Fact]
    public async Task SearchAsync_ShouldReturnMatchingProducts()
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

        var searchDto = new ProductSearchDto
        {
            Search = "Laptop",
            PageNumber = 1,
            PageSize = 10
        };

        _mockProductRepository
            .Setup(r => r.SearchAsync(It.IsAny<ProductSearchDto>()))
            .ReturnsAsync((products, 1));

        // Act
        var result = await _productService.SearchAsync(searchDto);

        // Assert
        Assert.Single(result.Products);
        Assert.Equal("Laptop", result.Products[0].ProductName);
        Assert.Equal(1, result.TotalCount);
        Assert.Equal(1, result.PageNumber);
    }

    [Fact]
    public async Task SearchAsync_ShouldThrowException_WhenMinPriceIsNegative()
    {
        // Arrange
        var searchDto = new ProductSearchDto
        {
            MinPrice = -100,
            PageNumber = 1,
            PageSize = 10
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _productService.SearchAsync(searchDto)
        );
    }

    [Fact]
    public async Task SearchAsync_ShouldThrowException_WhenMaxPriceIsNegative()
    {
        // Arrange
        var searchDto = new ProductSearchDto
        {
            MaxPrice = -500,
            PageNumber = 1,
            PageSize = 10
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _productService.SearchAsync(searchDto)
        );
    }

    [Fact]
    public async Task SearchAsync_ShouldThrowException_WhenMinPriceExceedsMaxPrice()
    {
        // Arrange
        var searchDto = new ProductSearchDto
        {
            MinPrice = 50000,
            MaxPrice = 10000
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _productService.SearchAsync(searchDto)
        );
    }

    [Fact]
    public async Task SearchAsync_ShouldReturnPaginationDetails()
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
        },
        new Product
        {
            ProductId = 2,
            ProductName = "Mouse",
            Price = 500,
            CategoryId = 1,
            Category = category
        }
    };

        var searchDto = new ProductSearchDto
        {
            PageNumber = 2,
            PageSize = 5
        };

        _mockProductRepository
            .Setup(r => r.SearchAsync(It.IsAny<ProductSearchDto>()))
            .ReturnsAsync((products, 12));

        // Act
        var result = await _productService.SearchAsync(searchDto);

        // Assert
        Assert.Equal(12, result.TotalCount);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(5, result.PageSize);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(2, result.Products.Count);
    }

    [Fact]
    public async Task SearchAsync_ShouldReturnEmptyList_WhenNoProductsMatch()
    {
        // Arrange
        var searchDto = new ProductSearchDto
        {
            Search = "NonExistingProduct"
        };

        _mockProductRepository
            .Setup(r => r.SearchAsync(It.IsAny<ProductSearchDto>()))
            .ReturnsAsync((new List<Product>(), 0));

        // Act
        var result = await _productService.SearchAsync(searchDto);

        // Assert
        Assert.Empty(result.Products);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
    }

    [Fact]
    public async Task SearchAsync_ShouldPassSearchCriteriaToRepository()
    {
        // Arrange
        var searchDto = new ProductSearchDto
        {
            Search = "Laptop",
            CategoryId = 1,
            MinPrice = 10000,
            MaxPrice = 80000,
            SortBy = "Price",
            SortOrder = "desc",
            PageNumber = 2,
            PageSize = 5
        };

        _mockProductRepository
            .Setup(r => r.SearchAsync(It.IsAny<ProductSearchDto>()))
            .ReturnsAsync((new List<Product>(), 0));

        // Act
        await _productService.SearchAsync(searchDto);

        // Assert
        _mockProductRepository.Verify(
            r => r.SearchAsync(
                It.Is<ProductSearchDto>(dto =>
                    dto.Search == "Laptop" &&
                    dto.CategoryId == 1 &&
                    dto.MinPrice == 10000 &&
                    dto.MaxPrice == 80000 &&
                    dto.SortBy == "Price" &&
                    dto.SortOrder == "desc" &&
                    dto.PageNumber == 2 &&
                    dto.PageSize == 5
                )
            ),
            Times.Once
        );
    }


}
