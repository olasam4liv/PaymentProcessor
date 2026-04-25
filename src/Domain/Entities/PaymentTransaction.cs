using Domain.BaseEntities;
using Domain.Payments;

namespace Domain.Entities;

public sealed class PaymentTransaction : AuditableEntity
{
    /// <summary>AES-encrypted account number stored at rest.</summary>
    public string EncryptedAccountNumber { get; set; } = string.Empty;

    /// <summary>Masked representation for display (e.g. ******7890).</summary>
    public string MaskedAccountNumber { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    /// <summary>Unique client-supplied reference (e.g. INV-1001).</summary>
    public string Reference { get; set; } = string.Empty;

    public PaymentStatus Status { get; set; }

    /// <summary>Error code populated when Status is Failed.</summary>
    public string? ErrorCode { get; set; }

    public DateTime? ProcessedAt { get; set; }
}
