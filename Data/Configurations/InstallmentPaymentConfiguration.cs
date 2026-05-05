using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class InstallmentPaymentConfiguration : IEntityTypeConfiguration<InstallmentPayment>
{
    public void Configure(EntityTypeBuilder<InstallmentPayment> builder)
    {
        builder.ToTable("InstallmentPayments");

        builder.HasKey(entity => entity.PaymentId);

        builder.Property(entity => entity.ContractId)
            .IsRequired();

        builder.Property(entity => entity.PaymentDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(entity => entity.Amount)
            .IsRequired();

        builder.Property(entity => entity.Notes)
            .HasMaxLength(1000);

        builder.Property(entity => entity.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(entity => entity.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(entity => entity.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.HasOne(entity => entity.InstallmentContract)
            .WithMany(entity => entity.Payments)
            .HasForeignKey(entity => entity.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(entity => entity.ContractId);
        builder.HasIndex(entity => entity.PaymentDate);
    }
}
