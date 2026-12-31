using Api.Contracts;
using Application.Common.Messaging;
using Application.Features.Auth;

namespace Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth").AllowAnonymous();

        group.MapPost("/register", async (RegisterRequest request, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(
                new RegisterCommand(request.FullName, request.Email, request.Password), ct);
            return Results.Created($"/api/users/{result.User.Id}", result);
        });

        group.MapPost("/login", async (LoginRequest request, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new LoginCommand(request.Email, request.Password), ct);
            return Results.Ok(result);
        });

        return app;
    }
}
