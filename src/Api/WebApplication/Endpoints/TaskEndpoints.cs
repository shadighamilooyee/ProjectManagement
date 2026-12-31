using System.Security.Claims;
using Api.Contracts;
using Api.Extensions;
using Application.Common.Messaging;
using Application.Features.Tasks;
using TaskStatus = Domain.Enums.TaskStatus;

namespace Api.Endpoints;

public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tasks").WithTags("Tasks").RequireAuthorization();

        group.MapGet("/", async (
            Guid? projectId,
            Guid? assignedToUserId,
            TaskStatus? status,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken ct) =>
        {
            var tasks = await sender.Send(
                new GetTasksQuery(user.GetUserId(), projectId, assignedToUserId, status), ct);
            return Results.Ok(tasks);
        });

        group.MapGet("/{id:guid}", async (
            Guid id,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken ct) =>
        {
            var task = await sender.Send(new GetTaskByIdQuery(id, user.GetUserId()), ct);
            return Results.Ok(task);
        });

        group.MapPost("/", async (
            CreateTaskRequest request,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken ct) =>
        {
            var task = await sender.Send(
                new CreateTaskCommand(
                    request.Title,
                    request.Description,
                    request.ProjectId,
                    user.GetUserId(),
                    request.AssignedToUserId), ct);
            return Results.Created($"/api/tasks/{task.Id}", task);
        });

        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateTaskRequest request,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken ct) =>
        {
            var task = await sender.Send(
                new UpdateTaskCommand(id, request.Title, request.Description, user.GetUserId()), ct);
            return Results.Ok(task);
        });

        group.MapPatch("/{id:guid}/status", async (
            Guid id,
            UpdateTaskStatusRequest request,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken ct) =>
        {
            var task = await sender.Send(
                new UpdateTaskStatusCommand(id, request.Status, user.GetUserId()), ct);
            return Results.Ok(task);
        });

        group.MapPut("/{id:guid}/assignee", async (
            Guid id,
            AssignTaskRequest request,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken ct) =>
        {
            var task = await sender.Send(
                new AssignTaskCommand(id, request.AssignedToUserId, user.GetUserId()), ct);
            return Results.Ok(task);
        });

        group.MapDelete("/{id:guid}", async (
            Guid id,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken ct) =>
        {
            await sender.Send(new DeleteTaskCommand(id, user.GetUserId()), ct);
            return Results.NoContent();
        });

        return app;
    }
}
