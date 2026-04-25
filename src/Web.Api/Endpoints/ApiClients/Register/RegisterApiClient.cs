
using Domain.Dtos;

namespace Web.Api.Endpoints.ApiClients.Register;

/// <summary>
/// Registers a new API client and generates authentication credentials.
/// </summary>
internal sealed class RegisterApiClient : IEndpoint
{
   // public sealed record Request(string Email, string Name);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost($"{Tags.ApiClients}/register", async (
            ApiClientDto request,
            ICommandHandler<RegisterApiClientCommand, CreateApiClientResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new RegisterApiClientCommand(request.Email, request.Name);
            Result<CreateApiClientResponse> result = await handler.Handle(command, cancellationToken);

            return Results.Ok(result);
        })
        .AddEndpointFilter<DecryptRequestDataEndpointFilter<ApiClientDto>>()
        .AllowAnonymous()
        .WithTags(Tags.ApiClients)
        .Produces<Result<CreateApiClientResponse>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .WithOpenApi(operation => new OpenApiOperation(operation)
        {
            Summary = "Register API client",
            Description = "Creates and profiles a new API client and returns the generated client key."
        });
    }
}
