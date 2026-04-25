using System.Net;
using Application.Abstractions.Authentication;
using Application.Authentication.Clients;
using Domain.Dtos;
using Microsoft.Extensions.Primitives;
using SharedKernel.Utilities;

namespace Web.Api.Filters;

public sealed class DecryptRequestDataEndpointFilter<T>(
    IOptions<AppSettings> settings,
    ILogger<DecryptRequestDataEndpointFilter<T>> logger,
    IAuthService authService) : IEndpointFilter
    where T : class
{
    private readonly AppSettings _settings = settings.Value;
    private readonly ILogger<DecryptRequestDataEndpointFilter<T>> _logger = logger;
    private readonly IAuthService _authService = authService;

    private const string ApiKey = "x-api-key";

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        if (!_settings.UseEncryptedPayload)
        {
            return await next(context);
        }

        int argumentIndex = FindEncryptedRequestArgumentIndex(context);
        if (argumentIndex < 0)
        {
            return Results.BadRequest(AppError.Failure("BadRequest", "Invalid Request Data"));
        }

        if (context.Arguments[argumentIndex] is not BaseEncryptedRequestDto request)
        {
            return Results.BadRequest(AppError.Failure("BadRequest", "Invalid Request Data"));
        }

        if (!request.IsValid(out string problemSource))
        {
            return Results.BadRequest(AppError.Failure("BadRequest", problemSource));
        }

        if (!string.IsNullOrWhiteSpace(request.EncryptedData) && !ServiceHelper.IsBase64String(request.EncryptedData))
        {
            return Results.BadRequest(AppError.Failure("BadRequest", problemSource));
        }

        try
        {
            if (!context.HttpContext.Request.Headers.TryGetValue(ApiKey, out StringValues extractedClientId))
            {
                _logger.LogWarning("Missing {HeaderName} header", ApiKey);
                //return Results.StatusCode((int)HttpStatusCode.Forbidden);
                return Results.BadRequest(AppError.Failure("BadRequest", "Invalid Api  Key"));
            }

            Result<GetApiClientResponse> client = await _authService.GetClientByKeyAsync(extractedClientId.ToString(), CancellationToken.None);

            if (!client.IsSuccess || client.Data is null ||
                string.IsNullOrWhiteSpace(client.Data.ClientKey) ||
                string.IsNullOrWhiteSpace(client.Data.ClientIv))
            {
                _logger.LogWarning("Invalid api key for request decryption");
                return Results.BadRequest(AppError.Failure("BadRequest", "Invalid Api Key"));
            }

            if (string.IsNullOrWhiteSpace(client.Data.SecretKey))
            {
                _logger.LogWarning("Missing encryption key for client {ApiKey}", extractedClientId.ToString());
                return Results.StatusCode((int)HttpStatusCode.Forbidden);
            }

            T deserializedData = await ServiceHelper.DecryptRequest<T>(request.EncryptedData!, client.Data.SecretKey, client.Data.ClientIv);
            context.Arguments[argumentIndex] = deserializedData;

            return await next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Decryption error for endpoint payload {PayloadType}", typeof(T).Name);
            return Results.BadRequest(AppError.Failure("BadRequest", "Decryption error"));
        }
    }

    private static int FindEncryptedRequestArgumentIndex(EndpointFilterInvocationContext context)
    {
        for (int i = 0; i < context.Arguments.Count; i++)
        {
            if (context.Arguments[i] is BaseEncryptedRequestDto)
            {
                return i;
            }
        }

        return -1;
    }
}
