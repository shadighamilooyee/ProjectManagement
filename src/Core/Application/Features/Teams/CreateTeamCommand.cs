using Domain.Dtos;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Teams;

public sealed record CreateTeamCommand(string Name, string? Description, Guid CreatedByUserId) : ICommand<TeamDto>;

public sealed class CreateTeamCommandHandler : IRequestHandler<CreateTeamCommand, TeamDto>
{
    private readonly IApplicationDbContext _db;

    public CreateTeamCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<TeamDto> Handle(CreateTeamCommand request, CancellationToken cancellationToken)
    {
        var creatorExists = await _db.Users.AnyAsync(u => u.Id == request.CreatedByUserId, cancellationToken);
        if (!creatorExists)
        {
            throw new ValidationException($"User '{request.CreatedByUserId}' does not exist.");
        }

        var team = Team.Create(request.Name, request.CreatedByUserId, request.Description);

        _db.Teams.Add(team);
        // The creator automatically becomes a member of the team.
        _db.TeamMembers.Add(TeamMember.Create(team.Id, team.CreatedByUserId));

        await _db.SaveChangesAsync(cancellationToken);

        return team.ToDto();
    }
}
