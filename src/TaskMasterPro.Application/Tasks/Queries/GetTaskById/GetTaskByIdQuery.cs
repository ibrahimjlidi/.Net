using MediatR;
using TaskMasterPro.Application.Common;

namespace TaskMasterPro.Application.Tasks.Queries.GetTaskById;

public record GetTaskByIdQuery(Guid Id) : IRequest<TaskDto>;

