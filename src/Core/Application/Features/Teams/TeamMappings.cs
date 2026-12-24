using Domain.Dtos;
using Domain.Entities;

namespace Application.Features.Teams;

public static class TeamMappings
{
    public static TeamDto ToDto(this Team team)
        => new(team.Id, team.Name, team.Description, team.CreatedByUserId, team.CreatedAtUtc);
}
