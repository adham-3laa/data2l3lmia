using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class TreasuryTransactionConfiguration : IEntityTypeConfiguration<TreasuryTransaction>
{
    public void Configure(EntityTypeBuilder<TreasuryTransaction> builder)
    {
        builder.ToTable(
            "TreasuryTransactions",
            tableBuilder => tableBuilder.HasCheckConstraint(
                "CK_TreasuryTransactions_ValidOwner",
                "(([OwnerType] = 1 AND [ShowroomAccountId] IS NOT NULL AND [CarPartnerId] IS NULL AND [InstallmentPartnerId] IS NULL) " +
                "OR ([OwnerType] = 2 AND [ShowroomAccountId] IS NULL AND [CarPartnerId] IS NOT NULL AND [InstallmentPartnerId] IS NULL) " +
                "OR ([OwnerType] = 3 AND [ShowroomAccountId] IS NULL AND [CarPartnerId] IS NULL AND [InstallmentPartnerId] IS NOT NULL))"));

        builder.HasKey(entity => entity.TreasuryTransactionId);

        builder.Property(entity => entity.OwnerType)
            .IsRequired();

        builder.Property(entity => entity.EntryDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(entity => entity.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(entity => entity.Direction)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(entity => entity.ReferenceId)
            .HasMaxLength(50);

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

        builder.HasOne(entity => entity.Treasury)
            .WithMany(entity => entity.Transactions)
            .HasForeignKey(entity => entity.TreasuryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.ShowroomAccount)
            .WithMany()
            .HasForeignKey(entity => entity.ShowroomAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.CarPartner)
            .WithMany()
            .HasForeignKey(entity => entity.CarPartnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.InstallmentPartner)
            .WithMany()
            .HasForeignKey(entity => entity.InstallmentPartnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(entity => entity.TreasuryId);
        builder.HasIndex(entity => entity.ShowroomAccountId);
        builder.HasIndex(entity => entity.CarPartnerId);
        builder.HasIndex(entity => entity.InstallmentPartnerId);
        builder.HasIndex(entity => new { entity.OwnerType, entity.EntryDate });
        builder.HasIndex(entity => new { entity.ReferenceType, entity.ReferenceId });
    }
}
