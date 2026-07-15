using FluentAssertions;
using Moq;
using TaskMasterPro.Application.Projects.Commands.CreateProject;
using TaskMasterPro.Domain.Entities;
using TaskMasterPro.Domain.Interfaces;
using Xunit;

namespace TaskMasterPro.Tests.Application;

public class CreateProjectHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IProjectRepository> _projectRepoMock = new();

    public CreateProjectHandlerTests()
    {
        _unitOfWorkMock.Setup(u => u.Projects).Returns(_projectRepoMock.Object);
        _projectRepoMock.Setup(r => r.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync((Project p, CancellationToken _) => p);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldReturnSuccessResult()
    {
        // Arrange
        var handler = new CreateProjectHandler(_unitOfWorkMock.Object);
        var command = new CreateProjectCommand("New Project", "Description", "owner-1", null);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Name.Should().Be("New Project");
        result.Value.OwnerId.Should().Be("owner-1");

        _projectRepoMock.Verify(r => r.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

