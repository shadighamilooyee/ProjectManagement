namespace Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    public ICollection<TeamMember> TeamMemberships { get; private set; } = new List<TeamMember>();
    public ICollection<Team> CreatedTeams { get; private set; } = new List<Team>();
    public ICollection<Project> CreatedProjects { get; private set; } = new List<Project>();
    public ICollection<TaskItem> CreatedTasks { get; private set; } = new List<TaskItem>();
    public ICollection<TaskItem> AssignedTasks { get; private set; } = new List<TaskItem>();

    private User()
    {
    }

    public static User Create(string fullName, string email, string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        return new User
        {
            Id = Guid.NewGuid(),
            FullName = fullName.Trim(),
            Email = email.Trim(),
            PasswordHash = passwordHash,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}
