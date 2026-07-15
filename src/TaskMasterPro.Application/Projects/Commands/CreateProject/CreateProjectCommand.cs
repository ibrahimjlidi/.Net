using MediatR;
using TaskMasterPro.Application.Common;

namespace TaskMasterPro.Application.Projects.Commands.CreateProject;

public record CreateProjectCommand(
    string Name,
    string? Description,
    string OwnerId,
    DateTime? Deadline
) : IRequest<Result<ProjectDto>>;

