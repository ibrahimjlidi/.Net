namespace TaskMasterPro.Application.Common;

public record TaskDto(
    Guid Id,
    string Title,
    string? Description,
    string Status,
    string Priority,
    DateTime? DueDate,
    string? AssigneeId,
    Guid ProjectId,
    bool IsOverdue,
    int CommentCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

