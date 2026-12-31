using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Dtos;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Tasks;

public sealed record GetTaskByIdQuery(Guid Id, Guid CurrentUserId) : IQuery<TaskDto>;

public sealed class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, TaskDto>
{
    private readonly IApplicationDbContext _db;

    public GetTaskByIdQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<TaskDto> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var task = await _db.Tasks
            .AsNoTracking()
            .Where(t => t.Id == request.Id)
            .Select(t => new
            {
                t.Project.TeamId,
                Dto = new TaskDto(
                    t.Id,
                    t.Title,
                    t.Description,
                    t.Status,
                    t.ProjectId,
                    t.CreatedByUserId,
                    t.AssignedToUserId,
                    t.CreatedAtUtc,
                    t.UpdatedAtUtc)
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw NotFoundException.For(nameof(TaskItem), request.Id);

        var isMember = await _db.TeamMembers.AnyAsync(
            m => m.TeamId == task.TeamId && m.UserId == request.CurrentUserId,
            cancellationToken);
        if (!isMember)
        {
            throw new ForbiddenException("You are not a member of this task's team.");
        }

        return task.Dto;
    }
}
