using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class CreditorPaymentConfiguration : IEntityTypeConfiguration<CreditorPayment>
{
    public void Configure(EntityTypeBuilder<CreditorPayment> builder)
    {
        builder.ToTable("CreditorPayments");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Amount)
            .HasPrecision(18, 2);

        builder.Property(e => e.Note)
            .HasMaxLength(500);

        builder.HasOne(e => e.Creditor)
            .WithMany(c => c.Payments)
            .HasForeignKey(e => e.CreditorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
