using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using StudentManagement.Api.DTOs;
using StudentManagement.Tests.Helpers;

namespace StudentManagement.Tests;

public class StudentApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public StudentApiTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_WithSeededAdminCredentials_ReturnsToken()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Email = "admin@gmail.com",
            Password = "Admin@123"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        Assert.NotNull(result);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.Equal("Admin", result.Role);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Email = "admin@gmail.com",
            Password = "WrongPassword123!"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AuthEndpoints_WithInvalidRequestModels_ReturnBadRequest()
    {
        using var client = _factory.CreateClient();

        var registerResponse = await client.PostAsJsonAsync("/api/auth/register", new RegisterDto());
        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new LoginDto());

        Assert.Equal(HttpStatusCode.BadRequest, registerResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, loginResponse.StatusCode);
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ReturnsBadRequest()
    {
        using var client = _factory.CreateClient();
        var register = new RegisterDto
        {
            Name = "Duplicate Student",
            Email = $"duplicate-{Guid.NewGuid():N}@example.com",
            Password = "Password123!",
            RegisterNumber = $"REG-{Guid.NewGuid():N}"[..20],
            Department = "Engineering",
            Year = 2,
            Phone = "9876543210"
        };

        var firstResponse = await client.PostAsJsonAsync("/api/auth/register", register);
        var secondResponse = await client.PostAsJsonAsync("/api/auth/register", register);

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, secondResponse.StatusCode);
    }

    [Fact]
    public async Task StudentWorkflow_RegisterLoginGetAndUpdateProfile_Succeeds()
    {
        using var client = _factory.CreateClient();
        var email = $"integration-{Guid.NewGuid():N}@example.com";
        var password = "Password123!";

        var registerResponse = await client.PostAsJsonAsync("/api/auth/register", new RegisterDto
        {
            Name = "Integration Student",
            Email = email,
            Password = password,
            RegisterNumber = $"REG-{Guid.NewGuid():N}"[..20],
            Department = "Computer Science",
            Year = 2,
            Phone = "9876543210"
        });

        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

        var login = await LoginAsync(client, email, password);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", login.Token);

        var profileResponse = await client.GetAsync("/api/students/me");
        Assert.Equal(HttpStatusCode.OK, profileResponse.StatusCode);
        var profile = await profileResponse.Content.ReadFromJsonAsync<StudentResponseDto>();
        Assert.NotNull(profile);
        Assert.Equal("Integration Student", profile.Name);

        var updateResponse = await client.PutAsJsonAsync($"/api/students/{profile.Id}", new UpdateStudentDto
        {
            Name = "Updated Integration Student",
            Department = "Mathematics",
            Year = 3,
            Phone = "9999999999"
        });

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updated = await updateResponse.Content.ReadFromJsonAsync<StudentResponseDto>();
        Assert.NotNull(updated);
        Assert.Equal("Updated Integration Student", updated.Name);
        Assert.Equal("Mathematics", updated.Department);
    }

    [Fact]
    public async Task StudentEndpoints_WithoutToken_ReturnUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/students/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task StudentRole_CannotAccessAdminEndpoints_ReturnsForbidden()
    {
        using var client = _factory.CreateClient();
        var email = $"student-role-{Guid.NewGuid():N}@example.com";
        var password = "Password123!";
        await RegisterAsync(client, email, password);
        var login = await LoginAsync(client, email, password);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", login.Token);

        var allResponse = await client.GetAsync("/api/students");
        var deleteResponse = await client.DeleteAsync("/api/students/999999");

        Assert.Equal(HttpStatusCode.Forbidden, allResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task AdminWorkflow_CanUpdateStudentAndReturnsNotFoundForMissingStudent()
    {
        using var client = _factory.CreateClient();
        var email = $"admin-update-{Guid.NewGuid():N}@example.com";
        await RegisterAsync(client, email, "Password123!");
        var adminLogin = await LoginAsync(client, "admin@gmail.com", "Admin@123");
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", adminLogin.Token);

        var students = await (await client.GetAsync("/api/students"))
            .Content.ReadFromJsonAsync<List<StudentResponseDto>>();
        var student = Assert.Single(students!, item => item.Email == email);

        var updateResponse = await client.PutAsJsonAsync($"/api/students/{student.Id}", new UpdateStudentDto
        {
            Name = "Admin Updated Student",
            Department = "Chemistry",
            Year = 4,
            Phone = "8888888888"
        });
        var missingUpdateResponse = await client.PutAsJsonAsync("/api/students/999999", new UpdateStudentDto
        {
            Name = "Missing",
            Department = "Chemistry",
            Year = 4,
            Phone = "8888888888"
        });

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingUpdateResponse.StatusCode);
    }

    [Fact]
    public async Task AdminDelete_WhenStudentDoesNotExist_ReturnsNotFound()
    {
        using var client = _factory.CreateClient();
        var adminLogin = await LoginAsync(client, "admin@gmail.com", "Admin@123");
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", adminLogin.Token);

        var response = await client.DeleteAsync("/api/students/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task AdminWorkflow_GetAllGetByIdAndDeleteStudent_Succeeds()
    {
        using var client = _factory.CreateClient();
        var studentEmail = $"admin-workflow-{Guid.NewGuid():N}@example.com";
        var studentPassword = "Password123!";
        var registerResponse = await client.PostAsJsonAsync("/api/auth/register", new RegisterDto
        {
            Name = "Admin Workflow Student",
            Email = studentEmail,
            Password = studentPassword,
            RegisterNumber = $"REG-{Guid.NewGuid():N}"[..20],
            Department = "Physics",
            Year = 1,
            Phone = "9876543210"
        });
        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

        var adminLogin = await LoginAsync(client, "admin@gmail.com", "Admin@123");
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", adminLogin.Token);

        var allResponse = await client.GetAsync("/api/students");
        Assert.Equal(HttpStatusCode.OK, allResponse.StatusCode);
        var students = await allResponse.Content.ReadFromJsonAsync<List<StudentResponseDto>>();
        Assert.NotNull(students);
        var student = Assert.Single(students.Where(item => item.Email == studentEmail));

        var getResponse = await client.GetAsync($"/api/students/{student.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var deleteResponse = await client.DeleteAsync($"/api/students/{student.Id}");
        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);

        var missingResponse = await client.GetAsync($"/api/students/{student.Id}");
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }

    private static async Task<LoginResponseDto> LoginAsync(
        HttpClient client,
        string email,
        string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Email = email,
            Password = password
        });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<LoginResponseDto>())!;
    }

    private static async Task RegisterAsync(
        HttpClient client,
        string email,
        string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/register", new RegisterDto
        {
            Name = "Test Student",
            Email = email,
            Password = password,
            RegisterNumber = $"REG-{Guid.NewGuid():N}"[..20],
            Department = "Computer Science",
            Year = 2,
            Phone = "9876543210"
        });
        response.EnsureSuccessStatusCode();
    }
}
