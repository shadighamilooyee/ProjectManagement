namespace Domain.Dtos;

public sealed record UserDto(Guid Id, string FullName, string Email, DateTime CreatedAtUtc);
