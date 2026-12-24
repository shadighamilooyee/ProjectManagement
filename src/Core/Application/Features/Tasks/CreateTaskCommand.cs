using Domain.Dtos;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Tasks;

public sealed record CreateTaskCommand(
    string Title,
    string? Description,
    Guid ProjectId,
    Guid CreatedByUserId,
    Guid? AssignedToUserId) : ICommand<TaskDto>;

public sealed class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, TaskDto>
{
    private readonly IApplicationDbContext _db;

    public CreateTaskCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<TaskDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var teamId = await _db.Projects
            .Where(p => p.Id == request.ProjectId)
            .Select(p => (Guid?)p.TeamId)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw NotFoundException.For(nameof(Project), request.ProjectId);

        var creatorIsMember = await _db.TeamMembers.AnyAsync(
            m => m.TeamId == teamId && m.UserId == request.CreatedByUserId,
            cancellationToken);
        if (!creatorIsMember)
        {
            throw new ValidationException($"User '{request.CreatedByUserId}' is not a member of the project's team.");
        }

        if (request.AssignedToUserId is { } assigneeId)
        {
            var assigneeIsMember = await _db.TeamMembers.AnyAsync(
                m => m.TeamId == teamId && m.UserId == assigneeId,
                cancellationToken);
            if (!assigneeIsMember)
            {
                throw new ValidationException($"Assigned user '{assigneeId}' is not a member of the project's team.");
            }
        }

        var task = TaskItem.Create(
            request.Title,
            request.ProjectId,
            request.CreatedByUserId,
            request.Description,
            request.AssignedToUserId);

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync(cancellationToken);

        return task.ToDto();
    }
}
