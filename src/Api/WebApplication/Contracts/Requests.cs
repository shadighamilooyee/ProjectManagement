using TaskStatus = Domain.Enums.TaskStatus;

namespace Api.Contracts;

public sealed record CreateUserRequest(string FullName, string Email);

public sealed record CreateTeamRequest(string Name, string? Description, Guid CreatedByUserId);

public sealed record AddTeamMemberRequest(Guid UserId);

public sealed record CreateProjectRequest(string Name, string? Description, Guid TeamId, Guid CreatedByUserId);

public sealed record CreateTaskRequest(
    string Title,
    string? Description,
    Guid ProjectId,
    Guid CreatedByUserId,
    Guid? AssignedToUserId);

public sealed record UpdateTaskRequest(string Title, string? Description);

public sealed record UpdateTaskStatusRequest(TaskStatus Status);

public sealed record AssignTaskRequest(Guid? AssignedToUserId);
