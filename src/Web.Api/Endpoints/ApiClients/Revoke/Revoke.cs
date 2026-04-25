namespace Web.Api.Endpoints.ApiClients.Revoke;

/// <summary>
/// Revokes an API client key and deactivates the associated client.
/// </summary>
internal sealed class Revoke : IEndpoint
{
    public sealed record Request(string ClientKey);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost($"{Tags.ApiClients}/revoke", async (
            Request request,
            ICommandHandler<RevokeApiClientCommand, bool> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new RevokeApiClientCommand(request.ClientKey);
            Result<bool> result = await handler.Handle(command, cancellationToken);

            return Results.Ok(result);
        })
        .AllowAnonymous()
        .WithTags(Tags.ApiClients)
        .Produces<Result<bool>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .WithOpenApi(operation => new OpenApiOperation(operation)
        {
            Summary = "Revoke API client key",
            Description = "Revokes an API client key and deactivates the client."
        });
    }
}
