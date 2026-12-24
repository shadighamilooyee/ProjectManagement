using Api.Contracts;
using Application.Common.Messaging;
using Application.Features.Users;

namespace Api.Endpoints;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users").WithTags("Users");

        group.MapGet("/", async (ISender sender, CancellationToken ct) =>
        {
            var users = await sender.Send(new GetUsersQuery(), ct);
            return Results.Ok(users);
        });

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var user = await sender.Send(new GetUserByIdQuery(id), ct);
            return Results.Ok(user);
        });

        group.MapPost("/", async (CreateUserRequest request, ISender sender, CancellationToken ct) =>
        {
            var user = await sender.Send(new CreateUserCommand(request.FullName, request.Email), ct);
            return Results.Created($"/api/users/{user.Id}", user);
        });

        return app;
    }
}
