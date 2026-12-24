namespace Domain.Dtos;

public sealed record TeamDetailsDto(
    Guid Id,
    string Name,
    string? Description,
    Guid CreatedByUserId,
    DateTime CreatedAtUtc,
    IReadOnlyList<TeamMemberDto> Members);
