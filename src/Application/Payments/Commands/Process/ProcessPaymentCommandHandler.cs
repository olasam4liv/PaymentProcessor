using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.DomainEvents.Payment;
using Domain.Entities;
using Domain.Payments;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Payments.Process;

internal sealed class ProcessPaymentCommandHandler(
    IApplicationDbContext context,
    IPaymentProtectionService paymentProtectionService,
    IDateTimeProvider dateTimeProvider)
    : ICommandHandler<ProcessPaymentCommand, ProcessPaymentResponse>
{
    public async Task<Result<ProcessPaymentResponse>> Handle(ProcessPaymentCommand command, CancellationToken cancellationToken)
    {
        bool referenceExists = await context.PaymentTransactions
            .AnyAsync(p => p.Reference == command.Reference, cancellationToken);

        if (referenceExists)
        {
            return Result.Failure<ProcessPaymentResponse>(
                PaymentTransactionErrors.DuplicateReference.Description,
                ResponseStatusCode.Conflict.ResponseCode);
        }

        Result<string> encryptedAccountResult;
        try
        {
            encryptedAccountResult = paymentProtectionService.EncryptAccountNumber(command.AccountNumber);
        }
        catch (Exception)
        {
            encryptedAccountResult = Result.Failure<string>(
                "Temporary service failure",
                "ENCRYPTION_TIMEOUT");
        }

        if (!encryptedAccountResult.IsSuccess || string.IsNullOrWhiteSpace(encryptedAccountResult.Data))
        {
            var failedTransaction = new PaymentTransaction
            {
                EncryptedAccountNumber = string.Empty,
                MaskedAccountNumber = MaskAccount(command.AccountNumber),
                Amount = command.Amount,
                Currency = command.Currency.ToUpperInvariant(),
                Reference = command.Reference,
                Status = Domain.Payments.PaymentStatus.Failed,
                ErrorCode = "ENCRYPTION_TIMEOUT",
                ProcessedAt = dateTimeProvider.UtcNow,
                CreatedAt = dateTimeProvider.UtcNow,
                UpdatedAt = dateTimeProvider.UtcNow
            };

            context.PaymentTransactions.Add(failedTransaction);
            await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            return Result.Failure<ProcessPaymentResponse>(
                "Temporary service failure",
                "ENCRYPTION_TIMEOUT");
        }

        var transaction = new PaymentTransaction
        {
            EncryptedAccountNumber = encryptedAccountResult.Data,
            MaskedAccountNumber = MaskAccount(command.AccountNumber),
            Amount = command.Amount,
            Currency = command.Currency.ToUpperInvariant(),
            Reference = command.Reference,
            Status = Domain.Payments.PaymentStatus.Success,
            ProcessedAt = dateTimeProvider.UtcNow,
            CreatedAt = dateTimeProvider.UtcNow,
            UpdatedAt = dateTimeProvider.UtcNow
        };

        transaction.AddDomainEvent(new PaymentTransactionCreatedDomainEvent(transaction.Id));

        context.PaymentTransactions.Add(transaction);
        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success(
            new ProcessPaymentResponse
            {
                TransactionId = transaction.Id,
                Status = "SUCCESS",
                Message = "Payment processed"
            },
            ResponseMessageReader.GetMessage(ResponseStatusCode.Successful.Value, "en"));
    }

    private static string MaskAccount(string accountNumber)
    {
        if (string.IsNullOrWhiteSpace(accountNumber) || accountNumber.Length <= 4)
        {
            return "****";
        }

        string lastFour = accountNumber[^4..];
        return new string('*', accountNumber.Length - 4) + lastFour;
    }
}
