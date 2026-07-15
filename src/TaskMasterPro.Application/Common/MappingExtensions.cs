using TaskMasterPro.Domain.Entities;

namespace TaskMasterPro.Application.Common;

public static class MappingExtensions
{
    public static ProjectDto ToDto(this Project project) => new(
        project.Id,
        project.Name,
        project.Description,
        project.Status.ToString(),
        project.Deadline,
        project.OwnerId,
        project.Tasks.Count,
        project.GetCompletionPercentage(),
        project.CreatedAt,
        project.UpdatedAt
    );

    public static TaskDto ToDto(this ProjectTask task) => new(
        task.Id,
        task.Title,
        task.Description,
        task.Status.ToString(),
        task.Priority.ToString(),
        task.DueDate,
        task.AssigneeId,
        task.ProjectId,
        task.IsOverdue(),
        task.Comments.Count,
        task.CreatedAt,
        task.UpdatedAt
    );
}

