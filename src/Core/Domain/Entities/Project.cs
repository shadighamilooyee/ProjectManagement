namespace Domain.Entities;

public class Project
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid TeamId { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public Team Team { get; private set; } = null!;
    public User CreatedByUser { get; private set; } = null!;
    public ICollection<TaskItem> Tasks { get; private set; } = new List<TaskItem>();

    private Project()
    {
    }

    public static Project Create(string name, Guid teamId, Guid createdByUserId, string? description = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (teamId == Guid.Empty)
        {
            throw new ArgumentException("Team id is required.", nameof(teamId));
        }

        if (createdByUserId == Guid.Empty)
        {
            throw new ArgumentException("Creator user id is required.", nameof(createdByUserId));
        }

        return new Project
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            TeamId = teamId,
            CreatedByUserId = createdByUserId,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}
