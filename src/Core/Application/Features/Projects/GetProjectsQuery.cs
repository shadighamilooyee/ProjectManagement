using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Projects;

public sealed record GetProjectsQuery(Guid CurrentUserId, Guid? TeamId) : IQuery<IReadOnlyList<ProjectDto>>;

public sealed class GetProjectsQueryHandler : IRequestHandler<GetProjectsQuery, IReadOnlyList<ProjectDto>>
{
    private readonly IApplicationDbContext _db;

    public GetProjectsQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ProjectDto>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Projects
            .AsNoTracking()
            .Where(p => p.Team.Members.Any(m => m.UserId == request.CurrentUserId));

        if (request.TeamId is { } teamId)
        {
            query = query.Where(p => p.TeamId == teamId);
        }

        return await query
            .OrderBy(p => p.Name)
            .Select(p => new ProjectDto(p.Id, p.Name, p.Description, p.TeamId, p.CreatedByUserId, p.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }
}
