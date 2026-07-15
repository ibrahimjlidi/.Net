using MediatR;
using TaskMasterPro.Application.Common;
using TaskMasterPro.Domain.Entities;
using TaskMasterPro.Domain.Exceptions;
using TaskMasterPro.Domain.Interfaces;

namespace TaskMasterPro.Application.Tasks.Queries.GetTaskById;

public class GetTaskByIdHandler : IRequestHandler<GetTaskByIdQuery, TaskDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetTaskByIdHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<TaskDto> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var task = await _unitOfWork.Tasks.GetByIdWithCommentsAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ProjectTask), request.Id);

        return task.ToDto();
    }
}

