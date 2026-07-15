using MediatR;
using TaskMasterPro.Application.Common;

namespace TaskMasterPro.Application.Projects.Queries.GetProjects;

public record GetProjectsQuery(string? OwnerId = null) : IRequest<IEnumerable<ProjectDto>>;

