
using ECommerce.Api.DTOs.Authentication;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using ECommerce.Api.Services.Interfaces;
using Moq;

namespace ECommerce.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IPasswordHasherService> _passwordHasher = new();
    private readonly Mock<IJwtTokenService> _jwtTokenService = new();

    private AuthService CreateService()
    {
        return new AuthService(
            _userRepository.Object,
            _passwordHasher.Object,
            _jwtTokenService.Object
        );
    }

    [Fact]
    public async Task RegisterAsync_ShouldRegisterCustomer_WhenEmailIsNew()
    {
        // Arrange
        var dto = new RegisterDto
        {
            Name = "Test Customer",
            Email = "customer@example.com",
            Password = "Customer@123"
        };

        _userRepository
            .Setup(r => r.GetByEmailAsync("customer@example.com"))
            .ReturnsAsync((User?)null);

        _passwordHasher
            .Setup(p => p.HashPassword("Customer@123"))
            .Returns("hashed-password");

        // Act
        var service = CreateService();
        var result = await service.RegisterAsync(dto);

        // Assert
        Assert.True(result);

        _userRepository.Verify(
            r => r.AddAsync(It.Is<User>(u =>
                u.Email == "customer@example.com" &&
                u.PasswordHash == "hashed-password" &&
                u.Role == "Customer"
            )),
            Times.Once
        );

        _userRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Once
        );
    }

    [Fact]
    public async Task RegisterAsync_ShouldReturnFalse_WhenEmailAlreadyExists()
    {
        // Arrange
        var dto = new RegisterDto
        {
            Name = "Test Customer",
            Email = "customer@example.com",
            Password = "Customer@123"
        };

        _userRepository
            .Setup(r => r.GetByEmailAsync("customer@example.com"))
            .ReturnsAsync(new User
            {
                Email = "customer@example.com"
            });

        // Act
        var service = CreateService();
        var result = await service.RegisterAsync(dto);

        // Assert
        Assert.False(result);

        _userRepository.Verify(
            r => r.AddAsync(It.IsAny<User>()),
            Times.Never
        );

        _userRepository.Verify(
            r => r.SaveChangesAsync(),
            Times.Never
        );
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnToken_WhenCredentialsAreValid()
    {
        // Arrange
        var dto = new LoginDto
        {
            Email = "customer@example.com",
            Password = "Customer@123"
        };

        var user = new User
        {
            UserId = 1,
            Name = "Test Customer",
            Email = "customer@example.com",
            PasswordHash = "hashed-password",
            Role = "Customer",
            IsActive = true
        };

        _userRepository
            .Setup(r => r.GetByEmailAsync("customer@example.com"))
            .ReturnsAsync(user);

        _passwordHasher
            .Setup(p => p.VerifyPassword("hashed-password", "Customer@123"))
            .Returns(true);

        _jwtTokenService
            .Setup(j => j.GenerateToken(user))
            .Returns("test-jwt-token");

        // Act
        var service = CreateService();
        var result = await service.LoginAsync(dto);

        // Assert
        Assert.Equal("test-jwt-token", result);

        _jwtTokenService.Verify(
            j => j.GenerateToken(user),
            Times.Once
        );
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnNull_WhenPasswordIsInvalid()
    {
        // Arrange
        var dto = new LoginDto
        {
            Email = "customer@example.com",
            Password = "WrongPassword"
        };

        var user = new User
        {
            UserId = 1,
            Email = "customer@example.com",
            PasswordHash = "hashed-password",
            Role = "Customer",
            IsActive = true
        };

        _userRepository
            .Setup(r => r.GetByEmailAsync("customer@example.com"))
            .ReturnsAsync(user);

        _passwordHasher
            .Setup(p => p.VerifyPassword("hashed-password", "WrongPassword"))
            .Returns(false);

        // Act
        var service = CreateService();
        var result = await service.LoginAsync(dto);

        // Assert
        Assert.Null(result);

        _jwtTokenService.Verify(
            j => j.GenerateToken(It.IsAny<User>()),
            Times.Never
        );
    }
    [Fact]
    public async Task LoginAsync_ShouldReturnNull_WhenUserIsInactive()
    {
        // Arrange
        var dto = new LoginDto
        {
            Email = "customer@example.com",
            Password = "Customer@123"
        };

        var user = new User
        {
            UserId = 1,
            Email = "customer@example.com",
            PasswordHash = "hashed-password",
            Role = "Customer",
            IsActive = false
        };

        _userRepository
            .Setup(r => r.GetByEmailAsync("customer@example.com"))
            .ReturnsAsync(user);

        // Act
        var service = CreateService();
        var result = await service.LoginAsync(dto);

        // Assert
        Assert.Null(result);

        _passwordHasher.Verify(
            p => p.VerifyPassword(
                It.IsAny<string>(),
                It.IsAny<string>()
            ),
            Times.Never
        );
    }
    [Fact]
    public async Task LoginAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        var dto = new LoginDto
        {
            Email = "unknown@example.com",
            Password = "Customer@123"
        };

        _userRepository
            .Setup(r => r.GetByEmailAsync("unknown@example.com"))
            .ReturnsAsync((User?)null);

        // Act
        var service = CreateService();
        var result = await service.LoginAsync(dto);

        // Assert
        Assert.Null(result);

        _passwordHasher.Verify(
            p => p.VerifyPassword(
                It.IsAny<string>(),
                It.IsAny<string>()
            ),
            Times.Never
        );
    }
}
