using FluentAssertions;
using TaskMasterPro.Domain.Entities;
using TaskMasterPro.Domain.Enums;
using TaskMasterPro.Domain.Exceptions;
using Xunit;


namespace TaskMasterPro.Tests.Domain;

public class ProjectTaskTests
{
    private static readonly Guid _projectId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidData_ShouldCreateTask()
    {
        var task = ProjectTask.Create("Fix bug #42", _projectId, "A critical bug", TaskPriority.High);

        task.Should().NotBeNull();
        task.Title.Should().Be("Fix bug #42");
        task.Priority.Should().Be(TaskPriority.High);
        task.Status.Should().Be(ProjectTaskStatus.Todo);
        task.ProjectId.Should().Be(_projectId);
    }

    [Fact]
    public void Create_WithEmptyTitle_ShouldThrowDomainException()
    {
        var act = () => ProjectTask.Create("", _projectId);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Transition_ShouldChangeStatus()
    {
        var task = ProjectTask.Create("Task", _projectId);
        task.Transition(ProjectTaskStatus.InProgress);
        task.Status.Should().Be(ProjectTaskStatus.InProgress);
    }

    [Fact]
    public void IsOverdue_WhenDueDatePassed_ShouldReturnTrue()
    {
        var task = ProjectTask.Create("Task", _projectId, dueDate: DateTime.UtcNow.AddDays(-1));
        task.IsOverdue().Should().BeTrue();
    }

    [Fact]
    public void IsOverdue_WhenTaskDone_ShouldReturnFalse()
    {
        var task = ProjectTask.Create("Task", _projectId, dueDate: DateTime.UtcNow.AddDays(-1));
        task.Transition(ProjectTaskStatus.Done);
        task.IsOverdue().Should().BeFalse();
    }

    [Fact]
    public void IsOverdue_WhenDueDateInFuture_ShouldReturnFalse()
    {
        var task = ProjectTask.Create("Task", _projectId, dueDate: DateTime.UtcNow.AddDays(5));
        task.IsOverdue().Should().BeFalse();
    }
}

