using MediatR;
using TaskMasterPro.Application.Common;

namespace TaskMasterPro.Application.Tasks.Queries.GetTasksByProject;

public record GetTasksByProjectQuery(Guid ProjectId) : IRequest<IEnumerable<TaskDto>>;

