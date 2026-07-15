using TaskMasterPro.Domain.Entities;
using TaskMasterPro.Domain.Enums;

namespace TaskMasterPro.Domain.Interfaces;

public interface ITaskRepository
{
    Task<ProjectTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ProjectTask?> GetByIdWithCommentsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProjectTask>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProjectTask>> GetByAssigneeAsync(string assigneeId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProjectTask>> GetOverdueAsync(CancellationToken cancellationToken = default);
    Task<ProjectTask> AddAsync(ProjectTask task, CancellationToken cancellationToken = default);
    Task UpdateAsync(ProjectTask task, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

