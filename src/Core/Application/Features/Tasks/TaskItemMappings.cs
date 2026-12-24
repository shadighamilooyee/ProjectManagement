using Domain.Dtos;
using Domain.Entities;

namespace Application.Features.Tasks;

public static class TaskItemMappings
{
    public static TaskDto ToDto(this TaskItem task)
        => new(
            task.Id,
            task.Title,
            task.Description,
            task.Status,
            task.ProjectId,
            task.CreatedByUserId,
            task.AssignedToUserId,
            task.CreatedAtUtc,
            task.UpdatedAtUtc);
}
