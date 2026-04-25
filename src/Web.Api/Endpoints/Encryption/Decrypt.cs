using Application.Abstractions.Messaging;
using Application.Encryption.Decrypt;
using Asp.Versioning;
using Microsoft.Extensions.Primitives;
using SharedKernel;
using Microsoft.OpenApi.Models;

namespace Web.Api.Endpoints.Encryption;

/// <summary>
/// Decrypts an encrypted string back to its original JSON payload.
/// </summary>
internal sealed class Decrypt : IEndpoint
{
    private const string ApiKey = "x-api-key";

    public sealed record Request(string EncryptedData);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("encryption/decrypt", async (
            Request request,
            HttpContext httpContext,
            ICommandHandler<DecryptDataCommand, string> handler,
            CancellationToken cancellationToken) =>
        {
            if (!httpContext.Request.Headers.TryGetValue(ApiKey, out StringValues apiKeyValues) || string.IsNullOrWhiteSpace(apiKeyValues.ToString()))
            {
                return Results.Json(
                    Result.Failure<string>("API key header is required", ResponseStatusCode.Forbidden.ResponseCode),
                    statusCode: StatusCodes.Status403Forbidden);
            }

            DecryptDataCommand command = new(request.EncryptedData, apiKeyValues.ToString());
            Result<string> result = await handler.Handle(command, cancellationToken);
            return ToHttpResult(result);
        })
        .AllowAnonymous()
        .MapToApiVersion(new ApiVersion(1, 0))
        .WithTags(Tags.Encryption)
        .Produces<Result<string>>(StatusCodes.Status200OK)
        .Produces<Result<string>>(StatusCodes.Status400BadRequest)
        .Produces<Result<string>>(StatusCodes.Status403Forbidden)
        .WithOpenApi(operation => new OpenApiOperation(operation)
        {
            Summary = "Decrypt encrypted text",
            Description = "Decrypts the provided encrypted string and returns the plain JSON string. Requires API key header."
        });
    }

    private static IResult ToHttpResult(Result<string> result)
    {
        if (result.IsSuccess)
        {
            return Results.Ok(result);
        }

        if (result.ResponseCode == ResponseStatusCode.Forbidden.ResponseCode)
        {
            return Results.Json(result, statusCode: StatusCodes.Status403Forbidden);
        }

        return Results.BadRequest(result);
    }
}
