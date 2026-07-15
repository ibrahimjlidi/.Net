using Microsoft.EntityFrameworkCore;
using TaskMasterPro.Domain.Entities;
using TaskMasterPro.Domain.Interfaces;

namespace TaskMasterPro.Infrastructure.Persistence.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context) => _context = context;

    public async Task<ProjectTask?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _context.Tasks.FindAsync(new object[] { id }, ct);

    public async Task<ProjectTask?> GetByIdWithCommentsAsync(Guid id, CancellationToken ct = default) =>
        await _context.Tasks
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<IEnumerable<ProjectTask>> GetByProjectAsync(Guid projectId, CancellationToken ct = default) =>
        await _context.Tasks
            .Where(t => t.ProjectId == projectId)
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .ToListAsync(ct);

    public async Task<IEnumerable<ProjectTask>> GetByAssigneeAsync(string assigneeId, CancellationToken ct = default) =>
        await _context.Tasks
            .Where(t => t.AssigneeId == assigneeId)
            .ToListAsync(ct);

    public async Task<IEnumerable<ProjectTask>> GetOverdueAsync(CancellationToken ct = default) =>
        await _context.Tasks
            .Where(t => t.DueDate.HasValue && t.DueDate.Value < DateTime.UtcNow &&
                        t.Status != Domain.Enums.ProjectTaskStatus.Done)
            .ToListAsync(ct);

    public async Task<ProjectTask> AddAsync(ProjectTask task, CancellationToken ct = default)
    {
        await _context.Tasks.AddAsync(task, ct);
        return task;
    }

    public Task UpdateAsync(ProjectTask task, CancellationToken ct = default)
    {
        _context.Tasks.Update(task);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var task = await _context.Tasks.FindAsync(new object[] { id }, ct);
        if (task is not null) _context.Tasks.Remove(task);
    }
}

