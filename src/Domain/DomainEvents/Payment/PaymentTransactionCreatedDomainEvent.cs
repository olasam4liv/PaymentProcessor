
namespace Domain.DomainEvents.Payment;

public sealed record PaymentTransactionCreatedDomainEvent(Guid PaymentTransactionId) : IDomainEvent;
