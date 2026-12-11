using Microsoft.Extensions.Logging;
using Moq;
using StudentManagement.Application.Common.Exceptions;
using StudentManagement.Application.Features.Students.Commands.CreateStudent;
using StudentManagement.Application.Interfaces;
using StudentManagement.Domain.Entities;

namespace StudentManagement.UnitTests;

public class CreateStudentCommandHandlerTests
{
    private readonly Mock<IStudentRepository> _studentRepoMock = new();
    private readonly Mock<ICourseRepository> _courseRepoMock = new();
    private readonly Mock<ILogger<CreateStudentCommandHandler>> _loggerMock = new();
    private readonly CreateStudentCommandHandler _handler;

    public CreateStudentCommandHandlerTests()
    {
        _handler = new CreateStudentCommandHandler(
            _studentRepoMock.Object,
            _courseRepoMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task HandleAsync_ShouldCreateStudent_WhenEmailIsUniqueAndCourseExists()
    {
        // Arrange
        var courseId = Guid.NewGuid();
        var course = new Course { Id = courseId, Title = "Software Engineering", Code = "SE101", Credits = 4 };
        var command = new CreateStudentCommand("Navidu Lakshan", "NAVIDU@Example.com", new DateTime(2003, 5, 10), courseId);

        _studentRepoMock.Setup(r => r.ExistsByEmailAsync("navidu@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _courseRepoMock.Setup(r => r.GetByIdAsync(courseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(course);

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Navidu Lakshan", result.FullName);
        Assert.Equal("navidu@example.com", result.Email);
        Assert.Equal("Software Engineering", result.CourseTitle);
        _studentRepoMock.Verify(r => r.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowBadRequestException_WhenEmailAlreadyExists()
    {
        // Arrange
        var command = new CreateStudentCommand("Test User", "existing@example.com", DateTime.UtcNow, Guid.NewGuid());
        _studentRepoMock.Setup(r => r.ExistsByEmailAsync("existing@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _handler.HandleAsync(command));
        _studentRepoMock.Verify(r => r.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowNotFoundException_WhenCourseDoesNotExist()
    {
        // Arrange
        var missingCourseId = Guid.NewGuid();
        var command = new CreateStudentCommand("Test User", "new@example.com", DateTime.UtcNow, missingCourseId);

        _studentRepoMock.Setup(r => r.ExistsByEmailAsync("new@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _courseRepoMock.Setup(r => r.GetByIdAsync(missingCourseId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Course?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _handler.HandleAsync(command));
    }
}
