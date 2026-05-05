using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class MonthlyExpensePaymentConfiguration : IEntityTypeConfiguration<MonthlyExpensePayment>
{
    public void Configure(EntityTypeBuilder<MonthlyExpensePayment> builder)
    {
        builder.ToTable("MonthlyExpensePayments");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.MonthlyExpenseId)
            .IsRequired();

        builder.Property(entity => entity.PaymentDate)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(entity => entity.Amount)
            .IsRequired();

        builder.Property(entity => entity.PaidAmount)
            .IsRequired()
            .HasDefaultValue(0m);

        builder.Property(entity => entity.Notes)
            .HasMaxLength(1000);

        builder.Property(entity => entity.FinancialTransactionId);

        builder.Property(entity => entity.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(entity => entity.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(entity => entity.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.HasOne(entity => entity.MonthlyExpense)
            .WithMany(me => me.Payments)
            .HasForeignKey(entity => entity.MonthlyExpenseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(entity => entity.FinancialTransaction)
            .WithMany()
            .HasForeignKey(entity => entity.FinancialTransactionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(entity => entity.MonthlyExpenseId);
        builder.HasIndex(entity => entity.PaymentDate);
    }
}
