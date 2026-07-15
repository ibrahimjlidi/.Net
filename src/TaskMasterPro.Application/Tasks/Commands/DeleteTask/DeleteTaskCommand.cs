using MediatR;
using TaskMasterPro.Application.Common;

namespace TaskMasterPro.Application.Tasks.Commands.DeleteTask;

public record DeleteTaskCommand(Guid Id) : IRequest<Result>;

