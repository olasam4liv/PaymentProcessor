namespace Domain.Responses;

public sealed class PaymentListItemResponse
{
    public Guid TransactionId { get; set; }
    public string ReferenceId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public sealed class PaginatedPaymentsResponse
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public IReadOnlyList<PaymentListItemResponse> Items { get; set; } = Array.Empty<PaymentListItemResponse>();
}
