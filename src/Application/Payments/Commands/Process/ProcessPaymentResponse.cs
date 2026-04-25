namespace Application.Payments.Process;

public sealed class ProcessPaymentResponse
{
    public Guid TransactionId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ErrorCode { get; set; }
}
