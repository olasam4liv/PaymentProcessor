using System.Text.Json;
using SharedKernel;

namespace Application.Interfaces;

public interface IEncryptionService
{
    Task<Result<string>> EncryptAsync(JsonElement payload, string clientId, CancellationToken cancellationToken = default);

    Task<Result<string>> DecryptAsync(string encryptedData, string clientId, CancellationToken cancellationToken = default);
}
