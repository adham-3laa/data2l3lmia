using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class ViolationConfiguration : IEntityTypeConfiguration<Violation>
{
    public void Configure(EntityTypeBuilder<Violation> builder)
    {
        builder.ToTable("Violations");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Amount)
            .HasPrecision(18, 2);

        builder.Property(e => e.Notes)
            .HasMaxLength(1000);

        builder.HasOne(e => e.Car)
            .WithMany(c => c.Violations)
            .HasForeignKey(e => e.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.FinancialTransaction)
            .WithMany()
            .HasForeignKey(e => e.FinancialTransactionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
