using MediatR;
using TaskMasterPro.Application.Common;
using TaskMasterPro.Domain.Entities;
using TaskMasterPro.Domain.Exceptions;
using TaskMasterPro.Domain.Interfaces;

namespace TaskMasterPro.Application.Projects.Commands.DeleteProject;

public class DeleteProjectHandler : IRequestHandler<DeleteProjectCommand, Result>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProjectHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        if (!await _unitOfWork.Projects.ExistsAsync(request.Id, cancellationToken))
            throw new NotFoundException(nameof(Project), request.Id);

        await _unitOfWork.Projects.DeleteAsync(request.Id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

