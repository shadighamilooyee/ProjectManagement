using Api.Contracts;
using Application.Common.Messaging;
using Application.Features.Teams;

namespace Api.Endpoints;

public static class TeamEndpoints
{
    public static IEndpointRouteBuilder MapTeamEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/teams").WithTags("Teams");

        group.MapGet("/", async (ISender sender, CancellationToken ct) =>
        {
            var teams = await sender.Send(new GetTeamsQuery(), ct);
            return Results.Ok(teams);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var team = await sender.Send(new GetTeamByIdQuery(id), ct);
            return Results.Ok(team);
        });

        group.MapPost("/", async (CreateTeamRequest request, ISender sender, CancellationToken ct) =>
        {
            var team = await sender.Send(
                new CreateTeamCommand(request.Name, request.Description, request.CreatedByUserId), ct);
            return Results.Created($"/api/teams/{team.Id}", team);
        });

        group.MapPost("/{teamId:guid}/members", async (Guid teamId, AddTeamMemberRequest request, ISender sender, CancellationToken ct) =>
        {
            var member = await sender.Send(new AddTeamMemberCommand(teamId, request.UserId), ct);
            return Results.Created($"/api/teams/{teamId}", member);
        });

        return app;
    }
}
