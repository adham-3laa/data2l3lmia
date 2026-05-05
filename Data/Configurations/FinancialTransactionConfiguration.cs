using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class FinancialTransactionConfiguration : IEntityTypeConfiguration<FinancialTransaction>
{
    public void Configure(EntityTypeBuilder<FinancialTransaction> builder)
    {
        builder.ToTable("FinancialTransactions");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.FinancialAccountId)
            .IsRequired();

        builder.Property(entity => entity.TransactionDate)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(entity => entity.Debit)
            .HasPrecision(18, 2);

        builder.Property(entity => entity.Credit)
            .HasPrecision(18, 2);

        builder.Property(entity => entity.Description)
            .HasMaxLength(500);

        builder.Property(entity => entity.ReceiptNo)
            .HasMaxLength(100);

        builder.Property(entity => entity.Notes)
            .HasMaxLength(1000);

        builder.Property(entity => entity.ReferenceId)
            .HasMaxLength(50);

        builder.Property(entity => entity.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(entity => entity.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(entity => entity.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.HasOne(entity => entity.FinancialAccount)
            .WithMany(entity => entity.Transactions)
            .HasForeignKey(entity => entity.FinancialAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(entity => entity.FinancialAccountId);
        builder.HasIndex(entity => new { entity.FinancialAccountId, entity.TransactionDate });
        builder.HasIndex(entity => entity.TransferGroupId);
        builder.HasIndex(entity => new { entity.ReferenceType, entity.ReferenceId });

        builder.ToTable(tableBuilder =>
        {
            tableBuilder.HasCheckConstraint("CK_FinancialTransactions_DebitCredit_Xor", "NOT ([Debit] > 0 AND [Credit] > 0)");
            tableBuilder.HasCheckConstraint("CK_FinancialTransactions_DebitOrCredit_Required", "(COALESCE([Debit], 0) > 0 OR COALESCE([Credit], 0) > 0)");
        });
    }
}
