using Domain.Dtos;
using Domain.Entities;

namespace Application.Features.Users;

public static class UserMappings
{
    public static UserDto ToDto(this User user)
        => new(user.Id, user.FullName, user.Email, user.CreatedAtUtc);
}
