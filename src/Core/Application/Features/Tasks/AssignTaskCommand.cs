using Domain.Dtos;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Tasks;

public sealed record AssignTaskCommand(Guid TaskId, Guid? AssignedToUserId) : ICommand<TaskDto>;

public sealed class AssignTaskCommandHandler : IRequestHandler<AssignTaskCommand, TaskDto>
{
    private readonly IApplicationDbContext _db;

    public AssignTaskCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<TaskDto> Handle(AssignTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == request.TaskId, cancellationToken)
            ?? throw NotFoundException.For(nameof(TaskItem), request.TaskId);

        if (request.AssignedToUserId is { } assigneeId)
        {
            var teamId = await _db.Projects
                .Where(p => p.Id == task.ProjectId)
                .Select(p => p.TeamId)
                .FirstAsync(cancellationToken);

            var assigneeIsMember = await _db.TeamMembers.AnyAsync(
                m => m.TeamId == teamId && m.UserId == assigneeId,
                cancellationToken);
            if (!assigneeIsMember)
            {
                throw new ValidationException($"Assigned user '{assigneeId}' is not a member of the project's team.");
            }

            task.AssignTo(assigneeId);
        }
        else
        {
            task.Unassign();
        }

        await _db.SaveChangesAsync(cancellationToken);

        return task.ToDto();
    }
}
