using Domain.Dtos;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Projects;

public sealed record GetProjectByIdQuery(Guid Id) : IQuery<ProjectDto>;

public sealed class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, ProjectDto>
{
    private readonly IApplicationDbContext _db;

    public GetProjectByIdQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<ProjectDto> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        return await _db.Projects
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(p => new ProjectDto(p.Id, p.Name, p.Description, p.TeamId, p.CreatedByUserId, p.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw NotFoundException.For(nameof(Project), request.Id);
    }
}
