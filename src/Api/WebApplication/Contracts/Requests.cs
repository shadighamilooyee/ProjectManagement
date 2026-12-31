using TaskStatus = Domain.Enums.TaskStatus;

namespace Api.Contracts;

public sealed record RegisterRequest(string FullName, string Email, string Password);

public sealed record LoginRequest(string Email, string Password);

public sealed record CreateTeamRequest(string Name, string? Description);

public sealed record AddTeamMemberRequest(Guid UserId);

public sealed record CreateProjectRequest(string Name, string? Description, Guid TeamId);

public sealed record CreateTaskRequest(
    string Title,
    string? Description,
    Guid ProjectId,
    Guid? AssignedToUserId);

public sealed record UpdateTaskRequest(string Title, string? Description);

public sealed record UpdateTaskStatusRequest(TaskStatus Status);

public sealed record AssignTaskRequest(Guid? AssignedToUserId);
