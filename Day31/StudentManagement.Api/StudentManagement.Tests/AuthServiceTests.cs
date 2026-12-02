using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Moq;
using StudentManagement.Api.DTOs;
using StudentManagement.Api.Models;
using StudentManagement.Api.Repositories;
using StudentManagement.Api.Services;

namespace StudentManagement.Tests;

public class AuthServiceTests
{
    private const string JwtKey = "test-key-that-is-at-least-32-characters-long";
    private const string JwtIssuer = "StudentManagement.Tests";
    private const string JwtAudience = "StudentManagement.Tests.Client";

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsLoginResponse()
    {
        var user = CreateUserWithPassword("Password123!");
        var userRepository = CreateUserRepository(user);
        var service = CreateAuthService(userRepository);

        var result = await service.LoginAsync(new LoginDto
        {
            Email = user.Email,
            Password = "Password123!"
        });

        Assert.NotNull(result);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.Equal(user.Id, result.UserId);
        Assert.Equal(user.Name, result.Name);
        Assert.Equal(user.Email, result.Email);
        Assert.Equal(user.Role, result.Role);
        userRepository.Verify(repository => repository.GetByEmailAsync(user.Email), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WithUnknownEmail_ReturnsNull()
    {
        var userRepository = CreateUserRepository(null);
        var service = CreateAuthService(userRepository);

        var result = await service.LoginAsync(new LoginDto
        {
            Email = "unknown@example.com",
            Password = "Password123!"
        });

        Assert.Null(result);
        userRepository.Verify(repository => repository.GetByEmailAsync("unknown@example.com"), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WithIncorrectPassword_ReturnsNull()
    {
        var user = CreateUserWithPassword("Password123!");
        var userRepository = CreateUserRepository(user);
        var service = CreateAuthService(userRepository);

        var result = await service.LoginAsync(new LoginDto
        {
            Email = user.Email,
            Password = "WrongPassword123!"
        });

        Assert.Null(result);
        userRepository.Verify(repository => repository.GetByEmailAsync(user.Email), Times.Once);
    }

    private static User CreateUserWithPassword(string password)
    {
        var user = new User
        {
            Id = 1,
            Name = "Test Student",
            Email = "student@example.com",
            Role = "Student"
        };

        user.PasswordHash = new PasswordHasher<User>()
            .HashPassword(user, password);

        return user;
    }

    private static Mock<IUserRepository> CreateUserRepository(User? user)
    {
        var repository = new Mock<IUserRepository>();
        repository
            .Setup(item => item.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync(user);

        return repository;
    }

    private static AuthService CreateAuthService(Mock<IUserRepository> userRepository)
    {
        var configuration = new Mock<IConfiguration>();
        var jwtSettings = new Mock<IConfigurationSection>();

        jwtSettings.Setup(section => section["Key"]).Returns(JwtKey);
        jwtSettings.Setup(section => section["Issuer"]).Returns(JwtIssuer);
        jwtSettings.Setup(section => section["Audience"]).Returns(JwtAudience);
        jwtSettings.Setup(section => section["ExpiryMinutes"]).Returns("60");
        configuration
            .Setup(item => item.GetSection("Jwt"))
            .Returns(jwtSettings.Object);

        return new AuthService(
            userRepository.Object,
            Mock.Of<IStudentRepository>(),
            configuration.Object);
    }
}
