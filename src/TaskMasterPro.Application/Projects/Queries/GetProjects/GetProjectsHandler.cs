using MediatR;
using TaskMasterPro.Application.Common;
using TaskMasterPro.Domain.Interfaces;

namespace TaskMasterPro.Application.Projects.Queries.GetProjects;

public class GetProjectsHandler : IRequestHandler<GetProjectsQuery, IEnumerable<ProjectDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProjectsHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<IEnumerable<ProjectDto>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
    {
        var projects = request.OwnerId is not null
            ? await _unitOfWork.Projects.GetByOwnerAsync(request.OwnerId, cancellationToken)
            : await _unitOfWork.Projects.GetAllAsync(cancellationToken);

        return projects.Select(p => p.ToDto());
    }
}

