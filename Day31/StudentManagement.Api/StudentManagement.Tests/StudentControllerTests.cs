using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentManagement.Api.Controllers;
using StudentManagement.Api.DTOs;
using StudentManagement.Api.Services;

namespace StudentManagement.Tests;

public class StudentControllerTests
{
    [Fact]
    public async Task GetMyProfile_WhenProfileExists_ReturnsOk()
    {
        var profile = new StudentResponseDto { Id = 1, UserId = 10, Name = "Student" };
        var service = new Mock<IStudentService>();
        service.Setup(item => item.GetByUserIdAsync(10)).ReturnsAsync(profile);
        var controller = CreateController(service.Object, 10, "Student");

        var result = await controller.GetMyProfile();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(profile, ok.Value);
    }

    [Fact]
    public async Task GetMyProfile_WhenProfileDoesNotExist_ReturnsNotFound()
    {
        var service = new Mock<IStudentService>();
        service.Setup(item => item.GetByUserIdAsync(10)).ReturnsAsync((StudentResponseDto?)null);
        var controller = CreateController(service.Object, 10, "Student");

        var result = await controller.GetMyProfile();

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetAllStudents_ReturnsOkWithStudents()
    {
        var students = new List<StudentResponseDto>
        {
            new() { Id = 1, Name = "Student One" },
            new() { Id = 2, Name = "Student Two" }
        };
        var service = new Mock<IStudentService>();
        service.Setup(item => item.GetAllAsync()).ReturnsAsync(students);
        var controller = CreateController(service.Object, 1, "Admin");

        var result = await controller.GetAllStudents();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(students, ok.Value);
    }

    [Fact]
    public async Task GetStudent_WhenStudentDoesNotExist_ReturnsNotFound()
    {
        var service = new Mock<IStudentService>();
        service.Setup(item => item.GetByIdAsync(99)).ReturnsAsync((StudentResponseDto?)null);
        var controller = CreateController(service.Object, 1, "Admin");

        var result = await controller.GetStudent(99);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task UpdateStudent_WhenStudentBelongsToCurrentUser_ReturnsOk()
    {
        var existing = new StudentResponseDto { Id = 5, UserId = 10 };
        var updated = new StudentResponseDto { Id = 5, UserId = 10, Name = "Updated" };
        var service = new Mock<IStudentService>();
        service.Setup(item => item.GetByIdAsync(5)).ReturnsAsync(existing);
        service.Setup(item => item.UpdateAsync(5, It.IsAny<UpdateStudentDto>())).ReturnsAsync(updated);
        var controller = CreateController(service.Object, 10, "Student");

        var result = await controller.UpdateStudent(5, new UpdateStudentDto());

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(updated, ok.Value);
    }

    [Fact]
    public async Task UpdateStudent_WhenStudentUpdatesAnotherProfile_ReturnsForbid()
    {
        var existing = new StudentResponseDto { Id = 5, UserId = 20 };
        var service = new Mock<IStudentService>();
        service.Setup(item => item.GetByIdAsync(5)).ReturnsAsync(existing);
        var controller = CreateController(service.Object, 10, "Student");

        var result = await controller.UpdateStudent(5, new UpdateStudentDto());

        Assert.IsType<ForbidResult>(result);
        service.Verify(item => item.UpdateAsync(It.IsAny<int>(), It.IsAny<UpdateStudentDto>()), Times.Never);
    }

    [Fact]
    public async Task UpdateStudent_WhenStudentDoesNotExist_ReturnsNotFound()
    {
        var service = new Mock<IStudentService>();
        service.Setup(item => item.GetByIdAsync(99)).ReturnsAsync((StudentResponseDto?)null);
        var controller = CreateController(service.Object, 10, "Student");

        var result = await controller.UpdateStudent(99, new UpdateStudentDto());

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task DeleteStudent_WhenDeleteSucceeds_ReturnsOk()
    {
        var service = new Mock<IStudentService>();
        service.Setup(item => item.DeleteAsync(5)).ReturnsAsync(true);
        var controller = CreateController(service.Object, 1, "Admin");

        var result = await controller.DeleteStudent(5);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task DeleteStudent_WhenStudentDoesNotExist_ReturnsNotFound()
    {
        var service = new Mock<IStudentService>();
        service.Setup(item => item.DeleteAsync(99)).ReturnsAsync(false);
        var controller = CreateController(service.Object, 1, "Admin");

        var result = await controller.DeleteStudent(99);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    private static StudentController CreateController(
        IStudentService service,
        int userId,
        string role)
    {
        var controller = new StudentController(service)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                    [
                        new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                        new Claim(ClaimTypes.Role, role)
                    ], "TestAuthentication"))
                }
            }
        };

        return controller;
    }
}
