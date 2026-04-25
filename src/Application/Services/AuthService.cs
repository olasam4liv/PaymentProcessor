using System.Net.Mail;
using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.ApiClients.Commands.Register;
using Application.Authentication.Clients;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using SharedKernel;
using SharedKernel.Helper;
using SharedKernel.Model;
using SharedKernel.Utilities;

namespace Application.Services;

internal sealed class AuthService(IApplicationDbContext context, ICacheService cacheService) : IAuthService
{
    private static readonly TimeSpan ClientByKeyCacheExpiration = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan ValidateClientCacheExpiration = TimeSpan.FromMinutes(2);
    private const string ClientKeyCacheKeyPrefix = "api-client:exists:";

    public async Task<Result<CreateApiClientResponse>> RegisterClientAsync(RegisterApiClientCommand payload, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Result.Failure<CreateApiClientResponse>(ResponseMessageReader.GetMessage(ResponseStatusCode.RequestCancelled), ResponseStatusCode.RequestCancelled.ResponseCode);
        }

        string email = payload.Email?.Trim() ?? string.Empty;
        string name = payload.Name?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
        {
            return Result.Failure<CreateApiClientResponse>("Invalid email format", ResponseStatusCode.ValidationError.ResponseCode);
        }

        if (string.IsNullOrWhiteSpace(name) || name.Length < 3)
        {
            return Result.Failure<CreateApiClientResponse>("Name must be at least 3 characters long", ResponseStatusCode.ValidationError.ResponseCode);
        }

        bool clientExists = await context.ApiClients.AnyAsync(c => c.Email == email, cancellationToken).ConfigureAwait(false);
        if (clientExists)
        {
            return Result.Failure<CreateApiClientResponse>(ResponseMessageReader.GetMessage(ResponseStatusCode.EmailOrPhoneNumberAlreadyExist), ResponseStatusCode.EmailOrPhoneNumberAlreadyExist.ResponseCode);
        }

        string clientKey = await GenerateUniqueClientKeyAsync(cancellationToken).ConfigureAwait(false);

        var newApiClient = new ApiClient
        {
            Iv = ServiceHelper.GenerateSecretCode(16),
            SecretKey = ServiceHelper.GenerateSecretCode(16),
            ClientKey = clientKey,
            Email = email,
            Name = name,
            IsActive = true
        };

        await context.ApiClients.AddAsync(newApiClient, cancellationToken).ConfigureAwait(false);
        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var response = new CreateApiClientResponse(newApiClient.Email, newApiClient.ClientKey, newApiClient.Name);

        var getClientResponse = new GetApiClientResponse(
            newApiClient.Email,
            newApiClient.ClientKey,
            newApiClient.Iv,
            newApiClient.SecretKey,
            newApiClient.IsActive);

        string clientCacheKey = GetClientByKeyCacheKey(newApiClient.ClientKey);
        string validateCacheKey = GetValidateClientCacheKey(newApiClient.ClientKey);

        await cacheService.SetAsync(clientCacheKey, getClientResponse, ClientByKeyCacheExpiration, cancellationToken).ConfigureAwait(false);
        await cacheService.SetAsync(validateCacheKey, true, ValidateClientCacheExpiration, cancellationToken).ConfigureAwait(false);

        return Result.Success(response, ResponseMessageReader.GetMessage(ResponseStatusCode.Successful));
    }

    public async Task<Result<bool>> RevokeClientKeyAsync(string clientKey, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Result.Failure<bool>(ResponseMessageReader.GetMessage(ResponseStatusCode.RequestCancelled), ResponseStatusCode.RequestCancelled.ResponseCode);
        }

        ApiClient? client = await context.ApiClients.FirstOrDefaultAsync(c => c.ClientKey == clientKey, cancellationToken).ConfigureAwait(false);

        if (client is null)
        {
            return Result.Failure<bool>(ResponseMessageReader.GetMessage(ResponseStatusCode.InvalidCredentials), ResponseStatusCode.InvalidCredentials.ResponseCode);
        }

        if (!client.IsActive)
        {
            return Result.Success(true, ResponseMessageReader.GetMessage(ResponseStatusCode.UserInactive));
        }

        client.IsActive = false;
        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        await cacheService.RemoveAsync(GetClientByKeyCacheKey(clientKey), cancellationToken).ConfigureAwait(false);
        await cacheService.RemoveAsync(GetValidateClientCacheKey(clientKey), cancellationToken).ConfigureAwait(false);

        return Result.Success(true, ResponseMessageReader.GetMessage(ResponseStatusCode.Successful));
    }

    public async Task<bool> ValidateClientAsync(string clientKey, CancellationToken cancellationToken)
    {
        
        if (string.IsNullOrWhiteSpace(clientKey) || cancellationToken.IsCancellationRequested)
        {
            return false;
        }

        string cacheKey = ClientKeyCacheKeyPrefix + clientKey;
        if (cacheService != null)
        {
            string? cached = await cacheService.GetAsync<string>(cacheKey, cancellationToken).ConfigureAwait(false);
            if (!string.IsNullOrWhiteSpace(cached))
            {
                return true;
            }
        }

        bool exists = await context.ApiClients.AnyAsync(x => x.ClientKey == clientKey && x.IsActive, cancellationToken).ConfigureAwait(false);
        if (exists && cacheService != null)
        {
            await cacheService.SetAsync<string>(cacheKey, "1", ClientByKeyCacheExpiration, cancellationToken).ConfigureAwait(false);
        }

        return exists;         
    }

    public async Task<Result<GetApiClientResponse>> GetClientByKeyAsync(string clientKey, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Result.Failure<GetApiClientResponse>(ResponseMessageReader.GetMessage(ResponseStatusCode.RequestCancelled), ResponseStatusCode.RequestCancelled.ResponseCode);
        }

        string cacheKey = GetClientByKeyCacheKey(clientKey);
        GetApiClientResponse? cachedClient = await cacheService.GetAsync<GetApiClientResponse>(cacheKey, cancellationToken).ConfigureAwait(false);
        if (cachedClient is not null)
        {
            return Result.Success(cachedClient, ResponseMessageReader.GetMessage(ResponseStatusCode.Successful));
        }

        ApiClient? client = await context.ApiClients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ClientKey == clientKey && c.IsActive, cancellationToken).ConfigureAwait(false);

        if (client is null)
        {
            return Result.Failure<GetApiClientResponse>(ResponseMessageReader.GetMessage(ResponseStatusCode.InvalidCredentials), ResponseStatusCode.InvalidCredentials.ResponseCode);
        }

        var dto = new GetApiClientResponse(client.Email, client.ClientKey, client.Iv, client.SecretKey, client.IsActive);

        await cacheService.SetAsync(cacheKey, dto, ClientByKeyCacheExpiration, cancellationToken).ConfigureAwait(false);

        return Result.Success(dto, ResponseMessageReader.GetMessage(ResponseStatusCode.Successful));
    }

    private static string GetClientByKeyCacheKey(string clientKey)
    {
        return $"auth:client:{clientKey}";
    }

    private static string GetValidateClientCacheKey(string clientKey)
    {
        return $"auth:validate:{clientKey}";
    }

    private async Task<string> GenerateUniqueClientKeyAsync(CancellationToken cancellationToken)
    {
        string clientKey;
        do
        {
            clientKey = ServiceHelper.GenerateHexToken(20);
        }
        while (await context.ApiClients.AnyAsync(c => c.ClientKey == clientKey, cancellationToken).ConfigureAwait(false));

        return clientKey;
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new MailAddress(email);
            return string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase);
            
        }
        catch
        {
            return false;
        }
    }
    // public static async Task<bool> DomainHasMailServer(string email)
    // {
    //     string domain = email.Split('@').Last();

    //     var lookup = new LookupClient();
    //     var result = check_inner;

    //     return result.Answers.MxRecords().Any();
    // }
}
