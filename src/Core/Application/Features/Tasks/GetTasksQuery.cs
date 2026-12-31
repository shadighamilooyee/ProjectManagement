using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Dtos;
using Microsoft.EntityFrameworkCore;
using TaskStatus = Domain.Enums.TaskStatus;

namespace Application.Features.Tasks;

public sealed record GetTasksQuery(
    Guid CurrentUserId,
    Guid? ProjectId,
    Guid? AssignedToUserId,
    TaskStatus? Status) : IQuery<IReadOnlyList<TaskDto>>;

public sealed class GetTasksQueryHandler : IRequestHandler<GetTasksQuery, IReadOnlyList<TaskDto>>
{
    private readonly IApplicationDbContext _db;

    public GetTasksQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<TaskDto>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
    {
        var query = _db.Tasks
            .AsNoTracking()
            .Where(t => t.Project.Team.Members.Any(m => m.UserId == request.CurrentUserId));

        if (request.ProjectId is { } projectId)
        {
            query = query.Where(t => t.ProjectId == projectId);
        }

        if (request.AssignedToUserId is { } assignedToUserId)
        {
            query = query.Where(t => t.AssignedToUserId == assignedToUserId);
        }

        if (request.Status is { } status)
        {
            query = query.Where(t => t.Status == status);
        }

        return await query
            .OrderByDescending(t => t.CreatedAtUtc)
            .Select(t => new TaskDto(
                t.Id,
                t.Title,
                t.Description,
                t.Status,
                t.ProjectId,
                t.CreatedByUserId,
                t.AssignedToUserId,
                t.CreatedAtUtc,
                t.UpdatedAtUtc))
            .ToListAsync(cancellationToken);
    }
}
