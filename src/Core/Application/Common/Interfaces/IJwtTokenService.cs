using Application.Common.Authentication;
using Domain.Entities;

namespace Application.Common.Interfaces;

public interface IJwtTokenService
{
    JwtToken GenerateToken(User user);
}
