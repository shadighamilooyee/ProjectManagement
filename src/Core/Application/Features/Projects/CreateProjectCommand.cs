using Domain.Dtos;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Projects;

public sealed record CreateProjectCommand(
    string Name,
    string? Description,
    Guid TeamId,
    Guid CreatedByUserId) : ICommand<ProjectDto>;

public sealed class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, ProjectDto>
{
    private readonly IApplicationDbContext _db;

    public CreateProjectCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<ProjectDto> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var teamExists = await _db.Teams.AnyAsync(t => t.Id == request.TeamId, cancellationToken);
        if (!teamExists)
        {
            throw NotFoundException.For(nameof(Team), request.TeamId);
        }

        var creatorIsMember = await _db.TeamMembers.AnyAsync(
            m => m.TeamId == request.TeamId && m.UserId == request.CreatedByUserId,
            cancellationToken);
        if (!creatorIsMember)
        {
            throw new ValidationException($"User '{request.CreatedByUserId}' is not a member of team '{request.TeamId}'.");
        }

        var project = Project.Create(request.Name, request.TeamId, request.CreatedByUserId, request.Description);
        _db.Projects.Add(project);
        await _db.SaveChangesAsync(cancellationToken);

        return project.ToDto();
    }
}
