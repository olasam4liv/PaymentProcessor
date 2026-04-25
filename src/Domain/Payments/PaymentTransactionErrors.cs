namespace Domain.Payments;

public static class PaymentTransactionErrors
{
    public static readonly AppError NotFound = AppError.NotFound(
        "Payment.NotFound",
        "Payment transaction was not found.");

    public static readonly AppError DuplicateReference = AppError.Conflict(
        "Payment.DuplicateReference",
        "A payment with this reference already exists.");

    public static readonly AppError EncryptionTimeout = AppError.Problem(
        "Payment.EncryptionTimeout",
        "Temporary service failure due to encryption timeout.");

    public static readonly AppError EncryptionFailed = AppError.Problem(
        "Payment.EncryptionFailed",
        "Failed to encrypt payment data.");
}
