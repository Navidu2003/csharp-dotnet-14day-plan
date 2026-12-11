using Moq;
using StudentManagement.Application.Common.Exceptions;
using StudentManagement.Application.Features.Students.Queries.GetStudentById;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;

namespace StudentManagement.UnitTests;

public class GetStudentByIdQueryHandlerTests
{
    private readonly Mock<IStudentRepository> _studentRepoMock = new();
    private readonly GetStudentByIdQueryHandler _handler;

    public GetStudentByIdQueryHandlerTests()
    {
        _handler = new GetStudentByIdQueryHandler(_studentRepoMock.Object);
    }

    [Fact]
    public async Task HandleAsync_ShouldReturnStudentDto_WhenStudentExists()
    {
        // Arrange
        var studentId = Guid.NewGuid();
        var student = new Student
        {
            Id = studentId,
            FullName = "Amaya Fernando",
            Email = "amaya@example.com",
            Course = new Course { Title = "Embedded Systems" }
        };
        _studentRepoMock.Setup(r => r.GetByIdAsync(studentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(student);

        // Act
        var result = await _handler.HandleAsync(new GetStudentByIdQuery(studentId));

        // Assert
        Assert.Equal(studentId, result.Id);
        Assert.Equal("Amaya Fernando", result.FullName);
        Assert.Equal("Embedded Systems", result.CourseTitle);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowNotFoundException_WhenStudentDoesNotExist()
    {
        // Arrange
        var missingId = Guid.NewGuid();
        _studentRepoMock.Setup(r => r.GetByIdAsync(missingId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Student?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(new GetStudentByIdQuery(missingId)));
    }
}
