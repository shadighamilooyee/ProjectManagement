using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Dtos;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using TaskStatus = Domain.Enums.TaskStatus;

namespace Application.Features.Tasks;

public sealed record UpdateTaskStatusCommand(
    Guid TaskId,
    TaskStatus Status,
    Guid RequestedByUserId) : ICommand<TaskDto>;

public sealed class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, TaskDto>
{
    private readonly IApplicationDbContext _db;

    public UpdateTaskStatusCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<TaskDto> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(request.Status))
        {
            throw new ValidationException($"Invalid task status '{request.Status}'.");
        }

        var task = await _db.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == request.TaskId, cancellationToken)
            ?? throw NotFoundException.For(nameof(TaskItem), request.TaskId);

        var isMember = await _db.TeamMembers.AnyAsync(
            m => m.TeamId == task.Project.TeamId && m.UserId == request.RequestedByUserId,
            cancellationToken);
        if (!isMember)
        {
            throw new ForbiddenException("You must be a member of the project's team to modify this task.");
        }

        task.ChangeStatus(request.Status);
        await _db.SaveChangesAsync(cancellationToken);

        return task.ToDto();
    }
}
