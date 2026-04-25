namespace Domain.Responses;

public sealed class ProcessPaymentSuccessResponse
{
    public Guid TransactionId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public sealed class ProcessPaymentFailureResponse
{
    public string Status { get; set; } = "FAILED";
    public string ErrorCode { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
