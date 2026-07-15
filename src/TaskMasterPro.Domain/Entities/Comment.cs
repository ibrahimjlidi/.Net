using TaskMasterPro.Domain.Common;
using TaskMasterPro.Domain.Exceptions;

namespace TaskMasterPro.Domain.Entities;

public class Comment : BaseEntity
{
    public string Content { get; private set; } = string.Empty;
    public string AuthorId { get; private set; } = string.Empty;
    public Guid TaskId { get; private set; }
    public ProjectTask Task { get; private set; } = null!;

    private Comment() { }

    public static Comment Create(string content, string authorId, Guid taskId)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("Comment content cannot be empty.");
        if (string.IsNullOrWhiteSpace(authorId))
            throw new DomainException("Author ID cannot be empty.");

        return new Comment
        {
            Content = content.Trim(),
            AuthorId = authorId,
            TaskId = taskId
        };
    }

    public void Edit(string newContent)
    {
        if (string.IsNullOrWhiteSpace(newContent))
            throw new DomainException("Comment content cannot be empty.");
        Content = newContent.Trim();
        UpdateTimestamp();
    }
}

