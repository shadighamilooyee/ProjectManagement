namespace Domain.Dtos;

public sealed record TeamDto(
    Guid Id,
    string Name,
    string? Description,
    Guid CreatedByUserId,
    DateTime CreatedAtUtc);
