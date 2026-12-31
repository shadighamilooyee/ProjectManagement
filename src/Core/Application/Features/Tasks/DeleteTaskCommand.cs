using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Tasks;

public sealed record DeleteTaskCommand(Guid TaskId, Guid RequestedByUserId) : ICommand<bool>;

public sealed class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, bool>
{
    private readonly IApplicationDbContext _db;

    public DeleteTaskCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<bool> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _db.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == request.TaskId, cancellationToken)
            ?? throw NotFoundException.For(nameof(TaskItem), request.TaskId);

        var isMember = await _db.TeamMembers.AnyAsync(
            m => m.TeamId == task.Project.TeamId && m.UserId == request.RequestedByUserId,
            cancellationToken);
        if (!isMember)
        {
            throw new ForbiddenException("You must be a member of the project's team to delete this task.");
        }

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync(cancellationToken);

        return true;
    }
}
