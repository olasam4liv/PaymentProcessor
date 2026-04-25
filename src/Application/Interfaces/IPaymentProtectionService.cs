using SharedKernel;

namespace Application.Interfaces;

public interface IPaymentProtectionService
{
    Result<string> EncryptAccountNumber(string accountNumber);
}
