namespace Domain.Entities;

public class Team
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public User CreatedByUser { get; private set; } = null!;
    public ICollection<TeamMember> Members { get; private set; } = new List<TeamMember>();
    public ICollection<Project> Projects { get; private set; } = new List<Project>();

    private Team()
    {
    }

    public static Team Create(string name, Guid createdByUserId, string? description = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (createdByUserId == Guid.Empty)
        {
            throw new ArgumentException("Creator user id is required.", nameof(createdByUserId));
        }

        return new Team
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            CreatedByUserId = createdByUserId,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}
