using Domain.Dtos;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Messaging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Tasks;

public sealed record UpdateTaskCommand(Guid TaskId, string Title, string? Description) : ICommand<TaskDto>;

public sealed class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, TaskDto>
{
    private readonly IApplicationDbContext _db;

    public UpdateTaskCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<TaskDto> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == request.TaskId, cancellationToken)
            ?? throw NotFoundException.For(nameof(TaskItem), request.TaskId);

        task.UpdateDetails(request.Title, request.Description);
        await _db.SaveChangesAsync(cancellationToken);

        return task.ToDto();
    }
}
