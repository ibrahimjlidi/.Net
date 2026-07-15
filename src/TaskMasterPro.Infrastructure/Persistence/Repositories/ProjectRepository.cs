using Microsoft.EntityFrameworkCore;
using TaskMasterPro.Domain.Entities;
using TaskMasterPro.Domain.Interfaces;

namespace TaskMasterPro.Infrastructure.Persistence.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _context;

    public ProjectRepository(AppDbContext context) => _context = context;

    public async Task<Project?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _context.Projects.FindAsync(new object[] { id }, ct);

    public async Task<Project?> GetByIdWithTasksAsync(Guid id, CancellationToken ct = default) =>
        await _context.Projects
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IEnumerable<Project>> GetAllAsync(CancellationToken ct = default) =>
        await _context.Projects.Include(p => p.Tasks).ToListAsync(ct);

    public async Task<IEnumerable<Project>> GetByOwnerAsync(string ownerId, CancellationToken ct = default) =>
        await _context.Projects
            .Include(p => p.Tasks)
            .Where(p => p.OwnerId == ownerId)
            .ToListAsync(ct);

    public async Task<Project> AddAsync(Project project, CancellationToken ct = default)
    {
        await _context.Projects.AddAsync(project, ct);
        return project;
    }

    public Task UpdateAsync(Project project, CancellationToken ct = default)
    {
        _context.Projects.Update(project);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var project = await _context.Projects.FindAsync(new object[] { id }, ct);
        if (project is not null) _context.Projects.Remove(project);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) =>
        await _context.Projects.AnyAsync(p => p.Id == id, ct);
}

