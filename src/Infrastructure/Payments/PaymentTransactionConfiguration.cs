using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Payments;

internal sealed class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransaction>
{
    public void Configure(EntityTypeBuilder<PaymentTransaction> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.EncryptedAccountNumber)
            .HasMaxLength(1024)
            .IsRequired();

        builder.Property(p => p.MaskedAccountNumber)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(p => p.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.Currency)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(p => p.Reference)
            .HasMaxLength(64)
            .IsRequired();

        builder.HasIndex(p => p.Reference)
            .IsUnique();

        builder.Property(p => p.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(p => p.ErrorCode)
            .HasMaxLength(64);
    }
}
