namespace Domain.Dtos;

public sealed record TeamMemberDto(
    Guid UserId,
    string FullName,
    string Email,
    DateTime JoinedAtUtc);
