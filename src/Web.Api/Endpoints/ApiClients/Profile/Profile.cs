
namespace Web.Api.Endpoints.ApiClients.Profile;

/// <summary>
/// Retrieves the profile information for an API client.
/// </summary>
internal sealed class Profile : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet($"{Tags.ApiClients}/profile/{{clientKey}}", async (
            string clientKey,
            IQueryHandler<GetApiClientProfileQuery, GetApiClientResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetApiClientProfileQuery(clientKey);
            Result<GetApiClientResponse> result = await handler.Handle(query, cancellationToken);

            return Results.Ok(result);
        })
        .AllowAnonymous()
        .WithTags(Tags.ApiClients)
        .Produces<Result<GetApiClientResponse>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .WithOpenApi(operation => new OpenApiOperation(operation)
        {
            Summary = "Get API client profile",
            Description = "Retrieves API client profile details by client key."
        });
    }
}
