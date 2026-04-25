

namespace Application.Services;

public sealed class EncryptionService(IAuthService authService) : IEncryptionService
{
	private readonly IAuthService _authService = authService;

	public async Task<Result<string>> EncryptAsync(JsonElement payload, string clientId, CancellationToken cancellationToken = default)
	{
		if (string.IsNullOrWhiteSpace(clientId))
		{
			return Result.Failure<string>(ResponseMessageReader.GetMessage(ResponseStatusCode.Forbidden), ResponseStatusCode.Forbidden.ResponseCode);
		}

		Result<GetApiClientResponse> client = await _authService.GetClientByKeyAsync(clientId, cancellationToken).ConfigureAwait(false);
		if (!client.IsSuccess || client.Data is null ||
			string.IsNullOrWhiteSpace(client.Data.SecretKey) ||
			string.IsNullOrWhiteSpace(client.Data.ClientIv))
		{
			return Result.Failure<string>(ResponseMessageReader.GetMessage(ResponseStatusCode.Forbidden), ResponseStatusCode.Forbidden.ResponseCode);
		}

		string plainJson = payload.GetRawText();
		string? encrypted = ServiceHelper.AesJsonEncryption(plainJson, client.Data.SecretKey, client.Data.ClientIv);

		if (string.IsNullOrWhiteSpace(encrypted))
		{
			return Result.Failure<string>(ResponseMessageReader.GetMessage(ResponseStatusCode.BadRequest), ResponseStatusCode.BadRequest.ResponseCode);
		}

		return Result.Success(encrypted, ResponseMessageReader.GetMessage(ResponseStatusCode.Successful));
	}

	public async Task<Result<string>> DecryptAsync(string encryptedData, string clientId, CancellationToken cancellationToken = default)
	{
		if (string.IsNullOrWhiteSpace(clientId))
		{
			return Result.Failure<string>(ResponseMessageReader.GetMessage(ResponseStatusCode.Forbidden), ResponseStatusCode.Forbidden.ResponseCode);
		}

		if (string.IsNullOrWhiteSpace(encryptedData))
		{
			return Result.Failure<string>(ResponseMessageReader.GetMessage(ResponseStatusCode.BadRequest), ResponseStatusCode.BadRequest.ResponseCode);
		}

		Result<GetApiClientResponse> client = await _authService.GetClientByKeyAsync(clientId, cancellationToken).ConfigureAwait(false);
		if (!client.IsSuccess || client.Data is null ||
			string.IsNullOrWhiteSpace(client.Data.SecretKey) ||
			string.IsNullOrWhiteSpace(client.Data.ClientIv))
		{
			return Result.Failure<string>(ResponseMessageReader.GetMessage(ResponseStatusCode.Forbidden), ResponseStatusCode.Forbidden.ResponseCode);
		}

		try
		{
			string decrypted = AesEncryption.Decrypt(encryptedData, client.Data.SecretKey, client.Data.ClientIv);
			return Result.Success(decrypted,ResponseMessageReader.GetMessage(ResponseStatusCode.Successful));
		}
		catch (Exception)
		{
			return Result.Failure<string>(ResponseMessageReader.GetMessage(ResponseStatusCode.BadRequest), ResponseStatusCode.BadRequest.ResponseCode);
		}
	}
}
