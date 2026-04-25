using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Payments;
using Domain.Responses;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Payments.GetById;

internal sealed class GetPaymentByIdQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetPaymentByIdQuery, ProcessPaymentSuccessResponse>
{
    public async Task<Result<ProcessPaymentSuccessResponse>> Handle(GetPaymentByIdQuery query, CancellationToken cancellationToken)
    {
        ProcessPaymentSuccessResponse? payment = await context.PaymentTransactions
            .Where(p => p.Id == query.TransactionId)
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
