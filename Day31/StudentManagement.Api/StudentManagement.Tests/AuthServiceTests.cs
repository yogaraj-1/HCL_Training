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
    public async Task RegisterAsync_WithUniqueDetails_CreatesUserAndStudent()
    {
        var userRepository = new Mock<IUserRepository>();
        var studentRepository = new Mock<IStudentRepository>();
        var createdUser = new User { Id = 22 };
        userRepository.Setup(item => item.EmailExistsAsync("new@example.com"))
            .ReturnsAsync(false);
        studentRepository.Setup(item => item.RegisterNumberExistsAsync("REG-22"))
            .ReturnsAsync(false);
        userRepository.Setup(item => item.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync(createdUser);
        var service = CreateAuthService(userRepository, studentRepository.Object);

        var result = await service.RegisterAsync(new RegisterDto
        {
            Name = "New Student",
            Email = "new@example.com",
            Password = "Password123!",
            RegisterNumber = "REG-22",
            Department = "Engineering",
            Year = 2,
            Phone = "9876543210"
        });

        Assert.True(result);
        userRepository.Verify(item => item.CreateAsync(It.Is<User>(user =>
            user.Name == "New Student" &&
            user.Email == "new@example.com" &&
            user.Role == "Student" &&
            !string.IsNullOrWhiteSpace(user.PasswordHash))), Times.Once);
        studentRepository.Verify(item => item.CreateAsync(It.Is<Student>(student =>
            student.UserId == createdUser.Id &&
            student.RegisterNumber == "REG-22" &&
            student.Department == "Engineering" &&
            student.Year == 2 &&
            student.Phone == "9876543210")), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailExists_ReturnsFalseWithoutCreating()
    {
        var userRepository = new Mock<IUserRepository>();
        var studentRepository = new Mock<IStudentRepository>();
        userRepository.Setup(item => item.EmailExistsAsync("existing@example.com"))
            .ReturnsAsync(true);
        var service = CreateAuthService(userRepository, studentRepository.Object);

        var result = await service.RegisterAsync(new RegisterDto
        {
            Email = "existing@example.com",
            RegisterNumber = "REG-23"
        });

        Assert.False(result);
        userRepository.Verify(item => item.CreateAsync(It.IsAny<User>()), Times.Never);
        studentRepository.Verify(item => item.RegisterNumberExistsAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_WhenRegisterNumberExists_ReturnsFalseWithoutCreating()
    {
        var userRepository = new Mock<IUserRepository>();
        var studentRepository = new Mock<IStudentRepository>();
        userRepository.Setup(item => item.EmailExistsAsync("new@example.com"))
            .ReturnsAsync(false);
        studentRepository.Setup(item => item.RegisterNumberExistsAsync("REG-24"))
            .ReturnsAsync(true);
        var service = CreateAuthService(userRepository, studentRepository.Object);

        var result = await service.RegisterAsync(new RegisterDto
        {
            Email = "new@example.com",
            RegisterNumber = "REG-24"
        });

        Assert.False(result);
        userRepository.Verify(item => item.CreateAsync(It.IsAny<User>()), Times.Never);
        studentRepository.Verify(item => item.CreateAsync(It.IsAny<Student>()), Times.Never);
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
        return CreateAuthService(userRepository, Mock.Of<IStudentRepository>());
    }

    private static AuthService CreateAuthService(
        Mock<IUserRepository> userRepository,
        IStudentRepository studentRepository)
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
            studentRepository,
            configuration.Object);
    }
}
