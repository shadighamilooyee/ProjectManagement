using System.Security.Claims;
using Api.Contracts;
using Api.Extensions;
using Application.Common.Messaging;
using Application.Features.Teams;

namespace Api.Endpoints;

public static class TeamEndpoints
{
    public static IEndpointRouteBuilder MapTeamEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/teams").WithTags("Teams").RequireAuthorization();

        group.MapGet("/", async (ClaimsPrincipal user, ISender sender, CancellationToken ct) =>
        {
            var teams = await sender.Send(new GetTeamsQuery(user.GetUserId()), ct);
            return Results.Ok(teams);
        });

        group.MapGet("/{id:guid}", async (Guid id, ClaimsPrincipal user, ISender sender, CancellationToken ct) =>
        {
            var team = await sender.Send(new GetTeamByIdQuery(id, user.GetUserId()), ct);
            return Results.Ok(team);
        });

        group.MapPost("/", async (CreateTeamRequest request, ClaimsPrincipal user, ISender sender, CancellationToken ct) =>
        {
            var team = await sender.Send(
                new CreateTeamCommand(request.Name, request.Description, user.GetUserId()), ct);
            return Results.Created($"/api/teams/{team.Id}", team);
        });

        group.MapPost("/{teamId:guid}/members", async (
            Guid teamId,
            AddTeamMemberRequest request,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken ct) =>
        {
            var member = await sender.Send(
                new AddTeamMemberCommand(teamId, request.UserId, user.GetUserId()), ct);
            return Results.Created($"/api/teams/{teamId}", member);
        });

        return app;
    }
}
