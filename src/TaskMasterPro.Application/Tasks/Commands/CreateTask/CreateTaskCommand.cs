using MediatR;
using TaskMasterPro.Application.Common;
using TaskMasterPro.Domain.Enums;

namespace TaskMasterPro.Application.Tasks.Commands.CreateTask;

public record CreateTaskCommand(
    string Title,
    Guid ProjectId,
    string? Description = null,
    TaskPriority Priority = TaskPriority.Medium,
    DateTime? DueDate = null,
    string? AssigneeId = null
) : IRequest<Result<TaskDto>>;

