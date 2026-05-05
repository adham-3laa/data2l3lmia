using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class DebtPaymentConfiguration : IEntityTypeConfiguration<DebtPayment>
{
    public void Configure(EntityTypeBuilder<DebtPayment> builder)
    {
        builder.ToTable("DebtPayments");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.DebtId)
            .IsRequired();

        builder.Property(entity => entity.PayDate)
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

        builder.HasOne(entity => entity.Debt)
            .WithMany(entity => entity.DebtPayments)
            .HasForeignKey(entity => entity.DebtId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.Account)
            .WithMany(entity => entity.DebtPayments)
            .HasForeignKey(entity => entity.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(entity => entity.DebtId);
        builder.HasIndex(entity => entity.PayDate);
        builder.HasIndex(entity => entity.AccountId);
    }
}
