using TaskMasterPro.Domain.Common;
using TaskMasterPro.Domain.Enums;
using TaskMasterPro.Domain.Exceptions;


namespace TaskMasterPro.Domain.Entities;

public class Project : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public ProjectStatus Status { get; private set; } = ProjectStatus.Planning;
    public DateTime? Deadline { get; private set; }
    public string OwnerId { get; private set; } = string.Empty;

    private readonly List<ProjectTask> _tasks = new();
    public IReadOnlyCollection<ProjectTask> Tasks => _tasks.AsReadOnly();

    private Project() { }

    public static Project Create(string name, string? description, string ownerId, DateTime? deadline = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Project name cannot be empty.");
        if (string.IsNullOrWhiteSpace(ownerId))
            throw new DomainException("Owner ID cannot be empty.");

        return new Project
        {
            Name = name.Trim(),
            Description = description?.Trim(),
            OwnerId = ownerId,
            Deadline = deadline
        };
    }

    public void Update(string name, string? description, DateTime? deadline)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Project name cannot be empty.");

        Name = name.Trim();
        Description = description?.Trim();
        Deadline = deadline;
        UpdateTimestamp();
    }

    public void ChangeStatus(ProjectStatus newStatus)
    {
        Status = newStatus;
        UpdateTimestamp();
    }

    public int GetCompletionPercentage()
    {
        if (!_tasks.Any()) return 0;
        var done = _tasks.Count(t => t.Status == ProjectTaskStatus.Done);
        return (int)Math.Round((double)done / _tasks.Count * 100);
    }
}

