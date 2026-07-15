using MediatR;
using TaskMasterPro.Application.Common;

namespace TaskMasterPro.Application.Projects.Commands.UpdateProject;

public record UpdateProjectCommand(
    Guid Id,
    string Name,
    string? Description,
    DateTime? Deadline
) : IRequest<Result<ProjectDto>>;

