using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentManagement.Api.Controllers;
using StudentManagement.Api.DTOs;
using StudentManagement.Api.Services;

namespace StudentManagement.Tests;

public class AuthControllerTests
{
    [Fact]
    public async Task Register_WhenServiceSucceeds_ReturnsOk()
    {
        var service = new Mock<IAuthService>();
        service.Setup(item => item.RegisterAsync(It.IsAny<RegisterDto>())).ReturnsAsync(true);
        var controller = new AuthController(service.Object);

        var result = await controller.Register(new RegisterDto());

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Register_WhenServiceFails_ReturnsBadRequest()
    {
        var service = new Mock<IAuthService>();
        service.Setup(item => item.RegisterAsync(It.IsAny<RegisterDto>())).ReturnsAsync(false);
        var controller = new AuthController(service.Object);

        var result = await controller.Register(new RegisterDto());

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Login_WhenServiceSucceeds_ReturnsOk()
    {
        var response = new LoginResponseDto { Token = "token", UserId = 1 };
        var service = new Mock<IAuthService>();
        service.Setup(item => item.LoginAsync(It.IsAny<LoginDto>())).ReturnsAsync(response);
        var controller = new AuthController(service.Object);

        var result = await controller.Login(new LoginDto());

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(response, ok.Value);
    }

    [Fact]
    public async Task Login_WhenServiceFails_ReturnsUnauthorized()
    {
        var service = new Mock<IAuthService>();
        service.Setup(item => item.LoginAsync(It.IsAny<LoginDto>()))
            .ReturnsAsync((LoginResponseDto?)null);
        var controller = new AuthController(service.Object);

        var result = await controller.Login(new LoginDto());

        Assert.IsType<UnauthorizedObjectResult>(result);
    }
}
