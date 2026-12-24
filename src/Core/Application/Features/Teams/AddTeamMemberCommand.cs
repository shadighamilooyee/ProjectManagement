using Domain.Dtos;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Teams;

public sealed record AddTeamMemberCommand(Guid TeamId, Guid UserId) : ICommand<TeamMemberDto>;

public sealed class AddTeamMemberCommandHandler : IRequestHandler<AddTeamMemberCommand, TeamMemberDto>
{
    private readonly IApplicationDbContext _db;

    public AddTeamMemberCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<TeamMemberDto> Handle(AddTeamMemberCommand request, CancellationToken cancellationToken)
    {
        var teamExists = await _db.Teams.AnyAsync(t => t.Id == request.TeamId, cancellationToken);
        if (!teamExists)
        {
            throw NotFoundException.For(nameof(Team), request.TeamId);
        }

        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken)
            ?? throw new ValidationException($"User '{request.UserId}' does not exist.");

        var alreadyMember = await _db.TeamMembers
            .AnyAsync(m => m.TeamId == request.TeamId && m.UserId == request.UserId, cancellationToken);
        if (alreadyMember)
        {
            throw new ValidationException($"User '{request.UserId}' is already a member of team '{request.TeamId}'.");
        }

        var membership = TeamMember.Create(request.TeamId, request.UserId);
        _db.TeamMembers.Add(membership);
        await _db.SaveChangesAsync(cancellationToken);

        return new TeamMemberDto(user.Id, user.FullName, user.Email, membership.JoinedAtUtc);
    }
}
