using System.Security.Claims;
using Api.Contracts;
using Api.Extensions;
using Application.Common.Messaging;
using Application.Features.Projects;

namespace Api.Endpoints;

public static class ProjectEndpoints
{
    public static IEndpointRouteBuilder MapProjectEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/projects").WithTags("Projects").RequireAuthorization();

        group.MapGet("/", async (
            Guid? teamId,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken ct) =>
        {
            var projects = await sender.Send(new GetProjectsQuery(user.GetUserId(), teamId), ct);
            return Results.Ok(projects);
        });

        group.MapGet("/{id:guid}", async (
            Guid id,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken ct) =>
        {
            var project = await sender.Send(new GetProjectByIdQuery(id, user.GetUserId()), ct);
            return Results.Ok(project);
        });

        group.MapPost("/", async (
            CreateProjectRequest request,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken ct) =>
        {
            var project = await sender.Send(
                new CreateProjectCommand(request.Name, request.Description, request.TeamId, user.GetUserId()), ct);
            return Results.Created($"/api/projects/{project.Id}", project);
        });

        return app;
    }
}
