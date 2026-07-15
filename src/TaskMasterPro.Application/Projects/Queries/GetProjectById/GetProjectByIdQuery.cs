using MediatR;
using TaskMasterPro.Application.Common;

namespace TaskMasterPro.Application.Projects.Queries.GetProjectById;

public record GetProjectByIdQuery(Guid Id) : IRequest<ProjectDto>;

