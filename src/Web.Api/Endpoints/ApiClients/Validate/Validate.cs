
namespace Web.Api.Endpoints.ApiClients.Validate;

/// <summary>
/// Validates whether an API client key is active and usable.
/// </summary>
internal sealed class Validate : IEndpoint
{
    public sealed record Request(string ClientKey);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost($"{Tags.ApiClients}/validate", async (
            Request request,
            IQueryHandler<ValidateApiClientQuery, bool> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new ValidateApiClientQuery(request.ClientKey);
            Result<bool> result = await handler.Handle(query, cancellationToken);

            return Results.Ok(result);
        })
        .AllowAnonymous()
        .WithTags(Tags.ApiClients)
        .Produces<Result<bool>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .WithOpenApi(operation => new OpenApiOperation(operation)
        {
            Summary = "Validate API client",
            Description = "Validates whether an API client key is active and usable."
        });
    }
}
