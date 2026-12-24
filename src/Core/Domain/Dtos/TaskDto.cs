using TaskStatus = Domain.Enums.TaskStatus;

namespace Domain.Dtos;

public sealed record TaskDto(
    Guid Id,
    string Title,
    string? Description,
    TaskStatus Status,
    Guid ProjectId,
    Guid CreatedByUserId,
    Guid? AssignedToUserId,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);
