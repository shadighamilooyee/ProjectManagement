namespace Domain.Entities;

public class TeamMember
{
    public Guid TeamId { get; private set; }
    public Guid UserId { get; private set; }
    public DateTime JoinedAtUtc { get; private set; }

    public Team Team { get; private set; } = null!;
    public User User { get; private set; } = null!;

    private TeamMember()
    {
    }

    public static TeamMember Create(Guid teamId, Guid userId)
    {
        if (teamId == Guid.Empty)
        {
            throw new ArgumentException("Team id is required.", nameof(teamId));
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User id is required.", nameof(userId));
        }

        return new TeamMember
        {
            TeamId = teamId,
            UserId = userId,
            JoinedAtUtc = DateTime.UtcNow
        };
    }
}
