using Domain.Dtos;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Tasks;

public sealed record GetTaskByIdQuery(Guid Id) : IQuery<TaskDto>;

public sealed class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, TaskDto>
{
    private readonly IApplicationDbContext _db;

    public GetTaskByIdQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<TaskDto> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        return await _db.Tasks
            .AsNoTracking()
            .Where(t => t.Id == request.Id)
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
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw NotFoundException.For(nameof(TaskItem), request.Id);
    }
}
