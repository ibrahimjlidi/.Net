using MediatR;
using TaskMasterPro.Application.Common;
using TaskMasterPro.Domain.Interfaces;

namespace TaskMasterPro.Application.Tasks.Queries.GetTasksByProject;

public class GetTasksByProjectHandler : IRequestHandler<GetTasksByProjectQuery, IEnumerable<TaskDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetTasksByProjectHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IEnumerable<TaskDto>> Handle(GetTasksByProjectQuery request, CancellationToken cancellationToken)
    {
        var tasks = await _unitOfWork.Tasks.GetByProjectAsync(request.ProjectId, cancellationToken);
        return tasks.Select(t => t.ToDto());
    }
}

