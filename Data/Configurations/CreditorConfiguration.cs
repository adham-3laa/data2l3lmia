using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class CreditorConfiguration : IEntityTypeConfiguration<Creditor>
{
    public void Configure(EntityTypeBuilder<Creditor> builder)
    {
        builder.ToTable("Creditors");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(e => e.TotalAmount)
            .HasPrecision(18, 2);

        builder.Property(e => e.PaidAmount)
            .HasDefaultValue(0)
            .HasPrecision(18, 2);

        builder.HasOne(e => e.Car)
            .WithMany()
            .HasForeignKey(e => e.CarId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(e => e.Payments)
            .WithOne(p => p.Creditor)
            .HasForeignKey(p => p.CreditorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
