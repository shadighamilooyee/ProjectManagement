namespace Domain.Dtos;

public sealed record ProjectDto(
    Guid Id,
    string Name,
    string? Description,
    Guid TeamId,
    Guid CreatedByUserId,
    DateTime CreatedAtUtc);
