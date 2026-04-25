namespace Domain.Dtos;

public class ProcessPaymentDto : BaseEncryptedRequestDto
{
    public string AccountNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
}
public sealed class ProcessPaymentDtoValidator : AbstractValidator<ProcessPaymentDto>
{
    public ProcessPaymentDtoValidator()
    {
        RuleFor(c => c.AccountNumber)
            .NotEmpty()
            .Length(10, 20)
            .Matches("^[0-9]+$");

        RuleFor(c => c.Amount)
            .GreaterThan(0);

        RuleFor(c => c.Currency)
            .NotEmpty()
            .Length(3)
            .Matches("^[A-Za-z]{3}$");

        RuleFor(c => c.Reference)
            .NotEmpty()
            .MaximumLength(64);
    }
}