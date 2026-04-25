namespace SharedKernel.DomainEvent;

public interface IDomainEventEntity
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1030:Use events where appropriate", Justification = "Domain event pattern intentionally uses method")]
    void AddDomainEvent(IDomainEvent domainEvent);

    void ClearDomainEvents();
}
