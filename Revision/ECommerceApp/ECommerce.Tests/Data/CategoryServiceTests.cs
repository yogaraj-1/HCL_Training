
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _mockRepository;
    private readonly CategoryService _categoryService;

    public CategoryServiceTests()
    {
        _mockRepository = new Mock<ICategoryRepository>();

        _categoryService = new CategoryService(
            _mockRepository.Object
        );
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllCategories()
    {
        // Arrange
        var categories = new List<Category>
        {
            new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            },
            new Category
            {
                CategoryId = 2,
                CategoryName = "Clothing"
            }
        };

        _mockRepository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(categories);

        // Act
        var result = await _categoryService.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Electronics", result[0].CategoryName);
        Assert.Equal("Clothing", result[1].CategoryName);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateCategory()
    {
        // Arrange
        var dto = new ECommerce.Api.DTOs.Categories.CreateCategoryDto
        {
            CategoryName = "Books",
            Description = "Educational books"
        };

        _mockRepository
            .Setup(r => r.ExistsByNameAsync("Books"))
            .ReturnsAsync(false);

        _mockRepository
            .Setup(r => r.AddAsync(It.IsAny<Category>()))
            .Returns(Task.CompletedTask);

        _mockRepository
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _categoryService.CreateAsync(dto);

        // Assert
        Assert.Equal("Books", result.CategoryName);

        _mockRepository.Verify(
            r => r.AddAsync(It.IsAny<Category>()),
            Times.Once
        );

        _mockRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Once
        );
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenCategoryExists()
    {
        // Arrange
        var dto = new ECommerce.Api.DTOs.Categories.CreateCategoryDto
        {
            CategoryName = "Electronics"
        };

        _mockRepository
            .Setup(r => r.ExistsByNameAsync("Electronics"))
            .ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _categoryService.CreateAsync(dto)
        );
    }
}
