using Application.Interfaces;
using Microsoft.Extensions.Options;
using SharedKernel;
using SharedKernel.Helper;
using SharedKernel.Utilities;

namespace Application.Services;

public sealed class PaymentProtectionService(IOptions<AppSettings> appSettingsOptions) : IPaymentProtectionService
{
    private readonly AppSettings _appSettings = appSettingsOptions.Value;

    public Result<string> EncryptAccountNumber(string accountNumber)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
        {
            return Result.Failure<string>(
                ResponseMessageReader.GetMessage(ResponseStatusCode.BadRequest.Value, "en"),
                ResponseStatusCode.BadRequest.ResponseCode);
        }

        string encryptionKey = _appSettings.PaymentSecurity.EncryptionKey;
        string encryptionIv = _appSettings.PaymentSecurity.EncryptionIv;

        if (string.IsNullOrWhiteSpace(encryptionKey) || string.IsNullOrWhiteSpace(encryptionIv))
        {
            return Result.Failure<string>("Temporary service failure", "ENCRYPTION_TIMEOUT");
        }

        try
        {
            string encrypted = AesEncryption.Encrypt(accountNumber, encryptionKey, encryptionIv);
            return Result.Success(encrypted, ResponseMessageReader.GetMessage(ResponseStatusCode.Successful.Value, "en"));
        }
        catch (Exception)
        {
            return Result.Failure<string>("Temporary service failure", "ENCRYPTION_TIMEOUT");
        }
    }
}
