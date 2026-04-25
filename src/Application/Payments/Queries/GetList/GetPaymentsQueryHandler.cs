using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Payments;
using Domain.Responses;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Payments.GetList;

internal sealed class GetPaymentsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetPaymentsQuery, PaginatedPaymentsResponse>
{
    private const int MaxPageSize = 100;

    public async Task<Result<PaginatedPaymentsResponse>> Handle(GetPaymentsQuery query, CancellationToken cancellationToken)
    {
        if (query.PageNumber < 1 || query.PageSize < 1)
        {
            return Result.Failure<PaginatedPaymentsResponse>(
                "PageNumber and PageSize must be greater than 0.",
                ResponseStatusCode.ValidationError.ResponseCode);
        }

        int pageSize = Math.Min(query.PageSize, MaxPageSize);

        IQueryable<Domain.Entities.PaymentTransaction> paymentsQuery = context.PaymentTransactions
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt);

        int totalCount = await paymentsQuery.CountAsync(cancellationToken);

        List<PaymentListItemResponse> items = await paymentsQuery
            .Skip((query.PageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PaymentListItemResponse
            {
                TransactionId = p.Id,
                ReferenceId = p.Reference,
                Status = p.Status == PaymentStatus.Success ? "SUCCESS" : "FAILED",
                Message = p.Status == PaymentStatus.Success ? "Payment processed" : "Temporary service failure"
            })
            .ToListAsync(cancellationToken);

        return Result.Success(
            new PaginatedPaymentsResponse
            {
                PageNumber = query.PageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                Items = items
            },
            ResponseMessageReader.GetMessage(ResponseStatusCode.Successful.Value, "en"));
    }
}
