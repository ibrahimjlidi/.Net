using TaskMasterPro.Domain.Common;
using TaskMasterPro.Domain.Enums;
using TaskMasterPro.Domain.Exceptions;


namespace TaskMasterPro.Domain.Entities;

public class ProjectTask : BaseEntity
{
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public ProjectTaskStatus Status { get; private set; } = ProjectTaskStatus.Todo;
    public TaskPriority Priority { get; private set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; private set; }
    public string? AssigneeId { get; private set; }
    public Guid ProjectId { get; private set; }
    public Project Project { get; private set; } = null!;

    private readonly List<Comment> _comments = new();
    public IReadOnlyCollection<Comment> Comments => _comments.AsReadOnly();

    private ProjectTask() { }

    public static ProjectTask Create(
        string title,
        Guid projectId,
        string? description = null,
        TaskPriority priority = TaskPriority.Medium,
        DateTime? dueDate = null,
        string? assigneeId = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Task title cannot be empty.");

        return new ProjectTask
        {
            Title = title.Trim(),
            Description = description?.Trim(),
            ProjectId = projectId,
            Priority = priority,
            DueDate = dueDate,
            AssigneeId = assigneeId
        };
    }

    public void Update(string title, string? description, TaskPriority priority, DateTime? dueDate, string? assigneeId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Task title cannot be empty.");

        Title = title.Trim();
        Description = description?.Trim();
        Priority = priority;
        DueDate = dueDate;
        AssigneeId = assigneeId;
        UpdateTimestamp();
    }

    public void Transition(ProjectTaskStatus newStatus)
    {
        Status = newStatus;
        UpdateTimestamp();
    }

    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }

    public bool IsOverdue() => DueDate.HasValue && DueDate.Value < DateTime.UtcNow && Status != ProjectTaskStatus.Done;
}
