using Api.Contracts;
using Application.Common.Messaging;
using Application.Features.Projects;

namespace Api.Endpoints;

public static class ProjectEndpoints
{
    public static IEndpointRouteBuilder MapProjectEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/projects").WithTags("Projects");

        group.MapGet("/", async (Guid? teamId, ISender sender, CancellationToken ct) =>
        {
            var projects = await sender.Send(new GetProjectsQuery(teamId), ct);
            return Results.Ok(projects);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var project = await sender.Send(new GetProjectByIdQuery(id), ct);
            return Results.Ok(project);
        });

        group.MapPost("/", async (CreateProjectRequest request, ISender sender, CancellationToken ct) =>
        {
            var project = await sender.Send(
                new CreateProjectCommand(request.Name, request.Description, request.TeamId, request.CreatedByUserId), ct);
            return Results.Created($"/api/projects/{project.Id}", project);
        });

        return app;
    }
}
