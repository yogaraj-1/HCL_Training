using Microsoft.EntityFrameworkCore;
using StudentManagement.Api.Authorization;
using StudentManagement.Api.Models;
using StudentManagement.Tests.Helpers;

namespace StudentManagement.Tests;

[Collection(DatabaseCollection.Name)]
public class AdminSeederTests
{
    private readonly SqliteTestFixture _fixture;

    public AdminSeederTests(SqliteTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task SeedAsync_WhenAdminDoesNotExist_CreatesAdmin()
    {
        var existingAdmin = await _fixture.Context.Users
            .FirstOrDefaultAsync(user => user.Role == "Admin");
        if (existingAdmin is not null)
        {
            _fixture.Context.Users.Remove(existingAdmin);
            await _fixture.Context.SaveChangesAsync();
        }

        await AdminSeeder.SeedAsync(_fixture.Context);
        var admin = await _fixture.Context.Users
            .SingleAsync(user => user.Role == "Admin");

        Assert.Equal("System Admin", admin.Name);
        Assert.Equal("admin@gmail.com", admin.Email);
        Assert.False(string.IsNullOrWhiteSpace(admin.PasswordHash));
    }

    [Fact]
    public async Task SeedAsync_WhenAdminExists_DoesNotCreateDuplicate()
    {
        await AdminSeeder.SeedAsync(_fixture.Context);
        var countBefore = await _fixture.Context.Users.CountAsync(user => user.Role == "Admin");

        await AdminSeeder.SeedAsync(_fixture.Context);
        var countAfter = await _fixture.Context.Users.CountAsync(user => user.Role == "Admin");

        Assert.Equal(countBefore, countAfter);
        Assert.Equal(1, countAfter);
    }
}
