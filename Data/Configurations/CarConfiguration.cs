using AlAlamiaCars.Data.Entities;
using AlAlamiaCars.Data.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class CarConfiguration : IEntityTypeConfiguration<Car>
{
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.ToTable("Cars");

        builder.HasKey(entity => entity.CarId);
        builder.Property(entity => entity.CarId)
            .ValueGeneratedOnAdd();

        builder.Property(entity => entity.PlateNumber)
            .HasMaxLength(50)
            .IsRequired(false);


        builder.Property(entity => entity.EntryDate)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(entity => entity.PurchasedFromName)
            .HasMaxLength(200);

        builder.Property(entity => entity.ModelYear);

        builder.Property(entity => entity.PurchasePrice)
            .HasPrecision(18, 2);

        builder.Property(entity => entity.ExpensesTotal)
            .HasPrecision(18, 2);

        builder.Property(entity => entity.CostTotal)
            .HasPrecision(18, 2);

        builder.Property(entity => entity.SalePrice)
            .HasPrecision(18, 2);

        builder.Property(entity => entity.PaidAmount)
            .HasPrecision(18, 2);

        builder.Property(entity => entity.RemainingAmount)
            .HasPrecision(18, 2);

        builder.Property(entity => entity.NetProfit)
            .HasPrecision(18, 2);

        builder.Property(entity => entity.SaleDate)
            .HasColumnType("date");

        builder.Property(entity => entity.Status)
            .IsRequired();

        builder.Property(entity => entity.Condition)
            .IsRequired()
            .HasDefaultValue(CarCondition.Used);

        builder.Property(entity => entity.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(entity => entity.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(entity => entity.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.HasOne(entity => entity.CarType)
            .WithMany(entity => entity.Cars)
            .HasForeignKey(entity => entity.CarTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.Color)
            .WithMany(entity => entity.Cars)
            .HasForeignKey(entity => entity.ColorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.PurchaseDebt)
            .WithMany()
            .HasForeignKey(entity => entity.PurchaseDebtId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(entity => entity.CarTypeId);
        builder.HasIndex(entity => entity.ColorId);
        builder.HasIndex(entity => entity.PurchaseDebtId);
        builder.HasIndex(entity => entity.Status);
        builder.HasIndex(entity => entity.EntryDate);
        builder.HasIndex(entity => entity.PlateNumber)
            .IsUnique()
            .HasFilter("[PlateNumber] IS NOT NULL AND [IsDeleted] = 0");
        builder.HasIndex(entity => entity.Condition);
    }
}
