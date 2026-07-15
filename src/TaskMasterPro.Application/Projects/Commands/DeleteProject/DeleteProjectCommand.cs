using MediatR;
using TaskMasterPro.Application.Common;

namespace TaskMasterPro.Application.Projects.Commands.DeleteProject;

public record DeleteProjectCommand(Guid Id) : IRequest<Result>;

