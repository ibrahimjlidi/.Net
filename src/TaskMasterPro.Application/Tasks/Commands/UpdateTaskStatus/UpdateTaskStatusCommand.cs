using MediatR;
using TaskMasterPro.Application.Common;
using TaskMasterPro.Domain.Enums;

namespace TaskMasterPro.Application.Tasks.Commands.UpdateTaskStatus;

public record UpdateTaskStatusCommand(Guid Id, ProjectTaskStatus NewStatus) : IRequest<Result<TaskDto>>;

