using System.Text.Json;
using Application.Abstractions.Messaging;
using Application.Encryption.Encrypt;
using Asp.Versioning;
using Microsoft.Extensions.Primitives;
using SharedKernel;
using Microsoft.OpenApi.Models;
using SharedKernel.MessageReader;

namespace Web.Api.Endpoints.Encryption;

/// <summary>
/// Encrypts a JSON payload using the provided client credentials.
/// </summary>
internal sealed class Encrypt : IEndpoint
{
    private const string ApiKey = "x-api-key";

    // Removed Request record; now accepting Dictionary<string, object> as the root request body

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("encryption/encrypt", async (
            Dictionary<string, object> payload,
            HttpContext httpContext,
            ICommandHandler<EncryptDataCommand, string> handler,
            CancellationToken cancellationToken) =>
        {
            if (!httpContext.Request.Headers.TryGetValue(ApiKey, out StringValues clientId))
            {
                return Results.Json(
                    Result.Failure<string>(ResponseMessageReader.GetMessage(ResponseStatusCode.Forbidden), ResponseStatusCode.Forbidden.ResponseCode),
                    statusCode: StatusCodes.Status403Forbidden);
            }

            // Serialize the dictionary to JSON and parse it into a JsonDocument
            string payloadJson = JsonSerializer.Serialize(payload);
            using var doc = JsonDocument.Parse(payloadJson);
            JsonElement clonedPayload = doc.RootElement.Clone();
            EncryptDataCommand command = new(clonedPayload, clientId.ToString());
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
            Summary = "Encrypt JSON payload",
            Description = "Encrypts the provided JSON object payload and returns encrypted text. Requires x-api-key header."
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
