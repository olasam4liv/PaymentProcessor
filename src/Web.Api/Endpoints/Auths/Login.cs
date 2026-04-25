using Application.Abstractions.Messaging;
using Application.Users.Login;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;
using Microsoft.OpenApi.Models;

namespace Web.Api.Endpoints.Users;

/// <summary>
/// Authenticates a user and returns an authentication token.
/// </summary>
internal sealed class Login : IEndpoint
{
    public sealed record Request(string Email, string Password);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost($"{Tags.Auth}/login", async (
            Request request,
            ICommandHandler<LoginUserCommand, string> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new LoginUserCommand(request.Email, request.Password);

            Result<string> result = await handler.Handle(command, cancellationToken);

            return Results.Ok(result);
        })
        .AllowAnonymous()
        .WithTags(Tags.Auth)
        .Produces<Result<string>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .WithOpenApi(operation => new OpenApiOperation(operation)
        {
            Summary = "User login",
            Description = "Authenticates a user with email and password. Returns 200 OK with an authentication token on successful login or 400 Bad Request if credentials are invalid."
        });
    }
}
