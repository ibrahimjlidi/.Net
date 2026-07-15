using MediatR;
using TaskMasterPro.Application.Common;
using TaskMasterPro.Domain.Entities;
using TaskMasterPro.Domain.Exceptions;
using TaskMasterPro.Domain.Interfaces;

namespace TaskMasterPro.Application.Projects.Queries.GetProjectById;

public class GetProjectByIdHandler : IRequestHandler<GetProjectByIdQuery, ProjectDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProjectByIdHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ProjectDto> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var project = await _unitOfWork.Projects.GetByIdWithTasksAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), request.Id);

        return project.ToDto();
    }
}

