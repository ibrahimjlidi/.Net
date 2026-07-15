using FluentAssertions;
using TaskMasterPro.Domain.Entities;
using TaskMasterPro.Domain.Enums;
using TaskMasterPro.Domain.Exceptions;
using Xunit;

namespace TaskMasterPro.Tests.Domain;

public class ProjectTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateProject()
    {
        // Arrange & Act
        var project = Project.Create("My Project", "A description", "user-123", DateTime.UtcNow.AddDays(30));

        // Assert
        project.Should().NotBeNull();
        project.Name.Should().Be("My Project");
        project.Description.Should().Be("A description");
        project.OwnerId.Should().Be("user-123");
        project.Status.Should().Be(ProjectStatus.Planning);
        project.Id.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithInvalidName_ShouldThrowDomainException(string? name)
    {
        // Act
        var act = () => Project.Create(name!, "desc", "owner-1");

        // Assert
        act.Should().Throw<DomainException>()
           .WithMessage("*name*");
    }

    [Fact]
    public void Create_WithEmptyOwnerId_ShouldThrowDomainException()
    {
        var act = () => Project.Create("Valid Name", null, "");
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void ChangeStatus_ShouldUpdateStatus()
    {
        var project = Project.Create("Test", null, "owner-1");
        project.ChangeStatus(ProjectStatus.Active);
        project.Status.Should().Be(ProjectStatus.Active);
        project.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void GetCompletionPercentage_WithNoTasks_ShouldReturnZero()
    {
        var project = Project.Create("Test", null, "owner-1");
        project.GetCompletionPercentage().Should().Be(0);
    }
}

