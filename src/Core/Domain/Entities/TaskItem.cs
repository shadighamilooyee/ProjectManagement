using TaskStatus = Domain.Enums.TaskStatus;

namespace Domain.Entities;

public class TaskItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskStatus Status { get; private set; }
    public Guid ProjectId { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public Guid? AssignedToUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    public Project Project { get; private set; } = null!;
    public User CreatedByUser { get; private set; } = null!;
    public User? AssignedToUser { get; private set; }

    private TaskItem()
    {
    }

    public static TaskItem Create(
        string title,
        Guid projectId,
        Guid createdByUserId,
        string? description = null,
        Guid? assignedToUserId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        if (projectId == Guid.Empty)
        {
            throw new ArgumentException("Project id is required.", nameof(projectId));
        }

        if (createdByUserId == Guid.Empty)
        {
            throw new ArgumentException("Creator user id is required.", nameof(createdByUserId));
        }

        if (assignedToUserId == Guid.Empty)
        {
            throw new ArgumentException("Assigned user id cannot be an empty value.", nameof(assignedToUserId));
        }

        return new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            Status = TaskStatus.Todo,
            ProjectId = projectId,
            CreatedByUserId = createdByUserId,
            AssignedToUserId = assignedToUserId,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}
