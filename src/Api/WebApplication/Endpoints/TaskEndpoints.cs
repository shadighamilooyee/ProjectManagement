using Api.Contracts;
using Application.Common.Messaging;
using Application.Features.Tasks;
using TaskStatus = Domain.Enums.TaskStatus;

namespace Api.Endpoints;

public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tasks").WithTags("Tasks");

        group.MapGet("/", async (Guid? projectId, Guid? assignedToUserId, TaskStatus? status, ISender sender, CancellationToken ct) =>
        {
            var tasks = await sender.Send(new GetTasksQuery(projectId, assignedToUserId, status), ct);
            return Results.Ok(tasks);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var task = await sender.Send(new GetTaskByIdQuery(id), ct);
            return Results.Ok(task);
        });

        group.MapPost("/", async (CreateTaskRequest request, ISender sender, CancellationToken ct) =>
        {
            var task = await sender.Send(
                new CreateTaskCommand(
                    request.Title,
                    request.Description,
                    request.ProjectId,
                    request.CreatedByUserId,
                    request.AssignedToUserId), ct);
            return Results.Created($"/api/tasks/{task.Id}", task);
        });

        group.MapPut("/{id:guid}", async (Guid id, UpdateTaskRequest request, ISender sender, CancellationToken ct) =>
        {
            var task = await sender.Send(new UpdateTaskCommand(id, request.Title, request.Description), ct);
            return Results.Ok(task);
        });

        group.MapPatch("/{id:guid}/status", async (Guid id, UpdateTaskStatusRequest request, ISender sender, CancellationToken ct) =>
        {
            var task = await sender.Send(new UpdateTaskStatusCommand(id, request.Status), ct);
            return Results.Ok(task);
        });

        group.MapPut("/{id:guid}/assignee", async (Guid id, AssignTaskRequest request, ISender sender, CancellationToken ct) =>
        {
            var task = await sender.Send(new AssignTaskCommand(id, request.AssignedToUserId), ct);
            return Results.Ok(task);
        });

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new DeleteTaskCommand(id), ct);
            return Results.NoContent();
        });

        return app;
    }
}
