using Domain.Dtos;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Teams;

public sealed record GetTeamsQuery : IQuery<IReadOnlyList<TeamDto>>;

public sealed class GetTeamsQueryHandler : IRequestHandler<GetTeamsQuery, IReadOnlyList<TeamDto>>
{
    private readonly IApplicationDbContext _db;

    public GetTeamsQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<TeamDto>> Handle(GetTeamsQuery request, CancellationToken cancellationToken)
    {
        return await _db.Teams
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .Select(t => new TeamDto(t.Id, t.Name, t.Description, t.CreatedByUserId, t.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }
}
