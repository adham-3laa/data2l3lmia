using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class FinancialAccountConfiguration : IEntityTypeConfiguration<FinancialAccount>
{
    public void Configure(EntityTypeBuilder<FinancialAccount> builder)
    {
        builder.ToTable("FinancialAccounts");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(entity => entity.AccountType)
            .IsRequired();

        builder.Property(entity => entity.BankName)
            .HasMaxLength(200);

        builder.Property(entity => entity.AccountNumber)
            .HasMaxLength(100);

        builder.Property(entity => entity.Branch)
            .HasMaxLength(200);

        builder.Property(entity => entity.IsActive)
            .HasDefaultValue(true);

        builder.Property(entity => entity.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(entity => entity.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(entity => entity.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.HasIndex(entity => entity.AccountType);
        builder.HasIndex(entity => entity.IsActive);

        builder.HasIndex(entity => new { entity.Name, entity.AccountType })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
