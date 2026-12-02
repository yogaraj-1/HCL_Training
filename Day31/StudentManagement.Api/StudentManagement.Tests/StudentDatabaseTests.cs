using Microsoft.AspNetCore.Identity;
using StudentManagement.Api.Models;
using StudentManagement.Api.Repositories;
using StudentManagement.Tests.Helpers;

namespace StudentManagement.Tests;

[Collection(DatabaseCollection.Name)]
public class StudentDatabaseTests
{
    private readonly SqliteTestFixture _fixture;

    public StudentDatabaseTests(SqliteTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Repositories_CreateAndReadStudentWithUser()
    {
        var userRepository = new UserRepository(_fixture.Context);
        var studentRepository = new StudentRepository(_fixture.Context);
        var email = $"student-{Guid.NewGuid():N}@example.com";
        var user = new User
        {
            Name = "Database Student",
            Email = email,
            Role = "Student",
            PasswordHash = new PasswordHasher<User>().HashPassword(null!, "Password123!")
        };

        await userRepository.CreateAsync(user);
        var student = await studentRepository.CreateAsync(new Student
        {
            UserId = user.Id,
            RegisterNumber = $"REG-{Guid.NewGuid():N}",
            Department = "Computer Science",
            Year = 2,
            Phone = "9876543210"
        });

        var resultById = await studentRepository.GetByIdAsync(student.Id);
        var resultByUserId = await studentRepository.GetByUserIdAsync(user.Id);

        Assert.NotNull(resultById);
        Assert.NotNull(resultByUserId);
        Assert.Equal(email, resultById.User.Email);
        Assert.Equal(student.Id, resultByUserId.Id);
    }

    [Fact]
    public async Task Repositories_UpdateAndDeleteStudent()
    {
        var userRepository = new UserRepository(_fixture.Context);
        var studentRepository = new StudentRepository(_fixture.Context);
        var user = new User
        {
            Name = "Update Student",
            Email = $"student-{Guid.NewGuid():N}@example.com",
            Role = "Student",
            PasswordHash = "hash"
        };

        await userRepository.CreateAsync(user);
        var student = await studentRepository.CreateAsync(new Student
        {
            UserId = user.Id,
            RegisterNumber = $"REG-{Guid.NewGuid():N}",
            Department = "Physics",
            Year = 1,
            Phone = "9876543210"
        });

        student.Department = "Mathematics";
        student.Year = 3;
        await studentRepository.UpdateAsync(student);
        var updated = await studentRepository.GetByIdAsync(student.Id);

        Assert.NotNull(updated);
        Assert.Equal("Mathematics", updated.Department);
        Assert.Equal(3, updated.Year);

        Assert.True(await studentRepository.DeleteAsync(student.Id));
        Assert.Null(await studentRepository.GetByIdAsync(student.Id));
        Assert.False(await studentRepository.DeleteAsync(student.Id));
    }

    [Fact]
    public async Task UserRepository_ReturnsExpectedResultsForLookupAndDelete()
    {
        var repository = new UserRepository(_fixture.Context);
        var user = new User
        {
            Name = "Repository User",
            Email = $"repository-{Guid.NewGuid():N}@example.com",
            PasswordHash = "hash"
        };
        _fixture.Context.Users.Add(user);
        await _fixture.Context.SaveChangesAsync();

        Assert.NotNull(await repository.GetByIdAsync(user.Id));
        Assert.Null(await repository.GetByIdAsync(-1));
        Assert.True(await repository.EmailExistsAsync(user.Email));
        Assert.False(await repository.EmailExistsAsync("missing@example.com"));
        Assert.True(await repository.DeleteAsync(user.Id));
        Assert.False(await repository.DeleteAsync(user.Id));
    }

    [Fact]
    public async Task StudentRepository_RegisterNumberExists_ReturnsExpectedResults()
    {
        var repository = new StudentRepository(_fixture.Context);
        var user = new User
        {
            Name = "Register Number User",
            Email = $"register-{Guid.NewGuid():N}@example.com",
            PasswordHash = "hash"
        };
        _fixture.Context.Users.Add(user);
        await _fixture.Context.SaveChangesAsync();
        var registerNumber = $"REG-{Guid.NewGuid():N}"[..20];
        _fixture.Context.Students.Add(new Student
        {
            UserId = user.Id,
            RegisterNumber = registerNumber,
            Department = "Science",
            Year = 1,
            Phone = "9876543210"
        });
        await _fixture.Context.SaveChangesAsync();

        Assert.True(await repository.RegisterNumberExistsAsync(registerNumber));
        Assert.False(await repository.RegisterNumberExistsAsync("REG-MISSING"));
    }
}
