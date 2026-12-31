using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Dtos;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Projects;

public sealed record GetProjectByIdQuery(Guid Id, Guid CurrentUserId) : IQuery<ProjectDto>;

public sealed class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, ProjectDto>
{
    private readonly IApplicationDbContext _db;

    public GetProjectByIdQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<ProjectDto> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var project = await _db.Projects
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(p => new
            {
                p.TeamId,
                Dto = new ProjectDto(p.Id, p.Name, p.Description, p.TeamId, p.CreatedByUserId, p.CreatedAtUtc)
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw NotFoundException.For(nameof(Project), request.Id);

        var isMember = await _db.TeamMembers.AnyAsync(
            m => m.TeamId == project.TeamId && m.UserId == request.CurrentUserId,
            cancellationToken);
        if (!isMember)
        {
            throw new ForbiddenException("You are not a member of this project's team.");
        }

        return project.Dto;
    }
}
