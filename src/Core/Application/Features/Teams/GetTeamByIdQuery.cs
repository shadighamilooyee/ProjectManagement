using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Dtos;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Teams;

public sealed record GetTeamByIdQuery(Guid Id, Guid CurrentUserId) : IQuery<TeamDetailsDto>;

public sealed class GetTeamByIdQueryHandler : IRequestHandler<GetTeamByIdQuery, TeamDetailsDto>
{
    private readonly IApplicationDbContext _db;

    public GetTeamByIdQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<TeamDetailsDto> Handle(GetTeamByIdQuery request, CancellationToken cancellationToken)
    {
        var isMember = await _db.TeamMembers.AnyAsync(
            m => m.TeamId == request.Id && m.UserId == request.CurrentUserId,
            cancellationToken);
        if (!isMember)
        {
            throw new ForbiddenException("You are not a member of this team.");
        }

        return await _db.Teams
            .AsNoTracking()
            .Where(t => t.Id == request.Id)
            .Select(t => new TeamDetailsDto(
                t.Id,
                t.Name,
                t.Description,
                t.CreatedByUserId,
                t.CreatedAtUtc,
                t.Members
                    .OrderBy(m => m.User.FullName)
                    .Select(m => new TeamMemberDto(m.UserId, m.User.FullName, m.User.Email, m.JoinedAtUtc))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw NotFoundException.For(nameof(Team), request.Id);
    }
}
