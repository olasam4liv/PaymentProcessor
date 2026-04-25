using Application.Abstractions.Messaging;

namespace Application.Payments.Process;

public sealed class ProcessPaymentCommand : ICommand<ProcessPaymentResponse>
{
    public string AccountNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
}
