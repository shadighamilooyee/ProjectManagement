using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Dtos;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Teams;

public sealed record AddTeamMemberCommand(Guid TeamId, Guid UserId, Guid RequestedByUserId) : ICommand<TeamMemberDto>;

public sealed class AddTeamMemberCommandHandler : IRequestHandler<AddTeamMemberCommand, TeamMemberDto>
{
    private readonly IApplicationDbContext _db;

    public AddTeamMemberCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<TeamMemberDto> Handle(AddTeamMemberCommand request, CancellationToken cancellationToken)
    {
        var team = await _db.Teams
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.TeamId, cancellationToken)
            ?? throw NotFoundException.For(nameof(Team), request.TeamId);

        if (team.CreatedByUserId != request.RequestedByUserId)
        {
            throw new ForbiddenException("Only the team creator can add members.");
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
