using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class CarDepositConfiguration : IEntityTypeConfiguration<CarDeposit>
{
    public void Configure(EntityTypeBuilder<CarDeposit> builder)
    {
        builder.ToTable("CarDeposits");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.DepositDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(entity => entity.Amount)
            .IsRequired();

        builder.Property(entity => entity.Description)
            .HasMaxLength(500);

        builder.Property(entity => entity.WithdrawnAmount)
            .HasPrecision(18, 2);

        builder.Property(entity => entity.RemainingAmount)
            .IsRequired();

        builder.Property(entity => entity.CarId);

        builder.Property(entity => entity.LinkedSaleId);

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

        builder.HasOne(entity => entity.Car)
            .WithMany(entity => entity.CarDeposits)
            .HasForeignKey(entity => entity.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.Account)
            .WithMany(entity => entity.CarDeposits)
            .HasForeignKey(entity => entity.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.LinkedSale)
            .WithOne(entity => entity.CarDeposit)
            .HasForeignKey<CarDeposit>(entity => entity.LinkedSaleId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(entity => entity.DepositDate);
        builder.HasIndex(entity => entity.CarId);
        builder.HasIndex(entity => entity.AccountId);
    }
}
