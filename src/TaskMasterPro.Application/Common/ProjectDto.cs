namespace TaskMasterPro.Application.Common;

public record ProjectDto(
    Guid Id,
    string Name,
    string? Description,
    string Status,
    DateTime? Deadline,
    string OwnerId,
    int TaskCount,
    int CompletionPercentage,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record ProjectSummaryDto(
    Guid Id,
    string Name,
    string Status,
    int CompletionPercentage,
    DateTime? Deadline
);

