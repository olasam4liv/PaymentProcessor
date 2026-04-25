using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Payments;
using Domain.Responses;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Payments.GetByReferenceId;

internal sealed class GetPaymentByReferenceIdQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetPaymentByReferenceIdQuery, ProcessPaymentSuccessResponse>
{
    public async Task<Result<ProcessPaymentSuccessResponse>> Handle(GetPaymentByReferenceIdQuery query, CancellationToken cancellationToken)
    {
        ProcessPaymentSuccessResponse? payment = await context.PaymentTransactions
            .Where(p => p.Reference == query.ReferenceId)
            .Select(p => new ProcessPaymentSuccessResponse
            {
                TransactionId = p.Id,
                Status = p.Status == PaymentStatus.Success ? "SUCCESS" : "FAILED",
                Message = p.Status == PaymentStatus.Success ? "Payment processed" : "Temporary service failure"
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (payment is null)
        {
            return Result.Failure<ProcessPaymentSuccessResponse>(
                PaymentTransactionErrors.NotFound.Description,
                ResponseStatusCode.ResourceNotFoundError.ResponseCode);
        }

        return Result.Success(
            payment,
            ResponseMessageReader.GetMessage(ResponseStatusCode.Successful.Value, "en"));
    }
}
