using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class DebtorPaymentConfiguration : IEntityTypeConfiguration<DebtorPayment>
{
    public void Configure(EntityTypeBuilder<DebtorPayment> builder)
    {
        builder.ToTable("DebtorPayments");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Amount)
            .HasPrecision(18, 2);

        builder.Property(e => e.Note)
            .HasMaxLength(500);

        builder.HasOne(e => e.Debtor)
            .WithMany(d => d.Payments)
            .HasForeignKey(e => e.DebtorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
