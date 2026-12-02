using Moq;
using StudentManagement.Api.DTOs;
using StudentManagement.Api.Models;
using StudentManagement.Api.Repositories;
using StudentManagement.Api.Services;

namespace StudentManagement.Tests;

public class StudentServiceTests
{
    [Fact]
    public async Task GetByIdAsync_WhenStudentExists_ReturnsMappedDto()
    {
        var student = CreateStudent();
        var repository = new Mock<IStudentRepository>();
        repository.Setup(item => item.GetByIdAsync(student.Id)).ReturnsAsync(student);
        var service = CreateService(repository);

        var result = await service.GetByIdAsync(student.Id);

        Assert.NotNull(result);
        Assert.Equal(student.Id, result.Id);
        Assert.Equal(student.User.Name, result.Name);
        Assert.Equal(student.User.Email, result.Email);
        Assert.Equal(student.RegisterNumber, result.RegisterNumber);
        Assert.Equal(student.User.Role, result.Role);
    }

    [Fact]
    public async Task GetByIdAsync_WhenStudentDoesNotExist_ReturnsNull()
    {
        var repository = new Mock<IStudentRepository>();
        repository.Setup(item => item.GetByIdAsync(99)).ReturnsAsync((Student?)null);
        var service = CreateService(repository);

        var result = await service.GetByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedStudents()
    {
        var students = new List<Student> { CreateStudent(), CreateStudent() };
        var repository = new Mock<IStudentRepository>();
        repository.Setup(item => item.GetAllAsync()).ReturnsAsync(students);
        var service = CreateService(repository);

        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal(students[0].User.Name, result[0].Name);
        Assert.Equal(students[1].User.Email, result[1].Email);
    }

    [Fact]
    public async Task UpdateAsync_WhenStudentExists_UpdatesStudentAndReturnsDto()
    {
        var student = CreateStudent();
        var repository = new Mock<IStudentRepository>();
        repository.Setup(item => item.GetByIdAsync(student.Id)).ReturnsAsync(student);
        repository.Setup(item => item.UpdateAsync(student)).ReturnsAsync(student);
        var service = CreateService(repository);
        var dto = new UpdateStudentDto
        {
            Name = "Updated Name",
            Department = "Mathematics",
            Year = 4,
            Phone = "9999999999"
        };

        var result = await service.UpdateAsync(student.Id, dto);

        Assert.NotNull(result);
        Assert.Equal("Updated Name", result.Name);
        Assert.Equal("Mathematics", result.Department);
        Assert.Equal(4, result.Year);
        Assert.Equal("9999999999", result.Phone);
        repository.Verify(item => item.UpdateAsync(student), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenStudentDoesNotExist_ReturnsNull()
    {
        var repository = new Mock<IStudentRepository>();
        repository.Setup(item => item.GetByIdAsync(99)).ReturnsAsync((Student?)null);
        var service = CreateService(repository);

        var result = await service.UpdateAsync(99, new UpdateStudentDto());

        Assert.Null(result);
        repository.Verify(item => item.UpdateAsync(It.IsAny<Student>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WhenStudentExists_DeletesStudentAndUser()
    {
        var student = CreateStudent();
        var studentRepository = new Mock<IStudentRepository>();
        var userRepository = new Mock<IUserRepository>();
        studentRepository.Setup(item => item.GetByIdAsync(student.Id)).ReturnsAsync(student);
        studentRepository.Setup(item => item.DeleteAsync(student.Id)).ReturnsAsync(true);
        userRepository.Setup(item => item.DeleteAsync(student.UserId)).ReturnsAsync(true);
        var service = new StudentService(studentRepository.Object, userRepository.Object);

        var result = await service.DeleteAsync(student.Id);

        Assert.True(result);
        studentRepository.Verify(item => item.DeleteAsync(student.Id), Times.Once);
        userRepository.Verify(item => item.DeleteAsync(student.UserId), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenStudentDoesNotExist_ReturnsFalse()
    {
        var studentRepository = new Mock<IStudentRepository>();
        var userRepository = new Mock<IUserRepository>();
        studentRepository.Setup(item => item.GetByIdAsync(99)).ReturnsAsync((Student?)null);
        var service = new StudentService(studentRepository.Object, userRepository.Object);

        var result = await service.DeleteAsync(99);

        Assert.False(result);
        studentRepository.Verify(item => item.DeleteAsync(It.IsAny<int>()), Times.Never);
        userRepository.Verify(item => item.DeleteAsync(It.IsAny<int>()), Times.Never);
    }

    private static StudentService CreateService(Mock<IStudentRepository> repository)
    {
        return new StudentService(repository.Object, Mock.Of<IUserRepository>());
    }

    private static Student CreateStudent()
    {
        var id = Random.Shared.Next(1, int.MaxValue);
        return new Student
        {
            Id = id,
            UserId = id,
            RegisterNumber = $"REG-{id}",
            Department = "Computer Science",
            Year = 2,
            Phone = "9876543210",
            User = new User
            {
                Id = id,
                Name = $"Student {id}",
                Email = $"student-{id}@example.com",
                Role = "Student",
                PasswordHash = "hash"
            }
        };
    }
}
