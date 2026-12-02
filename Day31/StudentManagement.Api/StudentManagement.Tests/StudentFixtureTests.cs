using StudentManagement.Api.Models;
using StudentManagement.Tests.Helpers;

namespace StudentManagement.Tests;

[Collection(DatabaseCollection.Name)]
public class StudentFixtureTests
{
    private readonly SqliteTestFixture _fixture;

    public StudentFixtureTests(SqliteTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task SqliteFixture_CreatesExpectedStudentRelationship()
    {
        var user = new User
        {
            Name = "Fixture Student",
            Email = $"student-{Guid.NewGuid():N}@example.com",
            PasswordHash = "hash",
            Role = "Student"
        };
        var student = new Student
        {
            RegisterNumber = $"REG-{Guid.NewGuid():N}",
            Department = "Engineering",
            Year = 4,
            Phone = "9876543210",
            User = user
        };

        _fixture.Context.Students.Add(student);
        await _fixture.Context.SaveChangesAsync();
        var saved = await _fixture.Context.Students.FindAsync(student.Id);

        Assert.NotNull(saved);
        Assert.True(saved.Id > 0);
        Assert.Equal(user.Id, saved.UserId);
    }

    [Fact]
    public async Task SqliteFixture_EnforcesUniqueEmail()
    {
        var email = $"unique-{Guid.NewGuid():N}@example.com";
        _fixture.Context.Users.Add(new User
        {
            Name = "First User",
            Email = email,
            PasswordHash = "hash"
        });
        await _fixture.Context.SaveChangesAsync();

        _fixture.Context.Users.Add(new User
        {
            Name = "Second User",
            Email = email,
            PasswordHash = "hash"
        });

        await Assert.ThrowsAsync<Microsoft.EntityFrameworkCore.DbUpdateException>(
            () => _fixture.Context.SaveChangesAsync());
        _fixture.Context.ChangeTracker.Clear();
    }
}
