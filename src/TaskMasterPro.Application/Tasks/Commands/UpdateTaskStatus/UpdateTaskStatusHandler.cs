using MediatR;
using TaskMasterPro.Application.Common;
using TaskMasterPro.Domain.Entities;
using TaskMasterPro.Domain.Exceptions;
using TaskMasterPro.Domain.Interfaces;

namespace TaskMasterPro.Application.Tasks.Commands.UpdateTaskStatus;

public class UpdateTaskStatusHandler : IRequestHandler<UpdateTaskStatusCommand, Result<TaskDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateTaskStatusHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<TaskDto>> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ProjectTask), request.Id);

        task.Transition(request.NewStatus);
        await _unitOfWork.Tasks.UpdateAsync(task, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TaskDto>.Success(task.ToDto());
    }
}

