using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class CarDueConfiguration : IEntityTypeConfiguration<CarDue>
{
    public void Configure(EntityTypeBuilder<CarDue> builder)
    {
        builder.ToTable("CarDues");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.DueDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(entity => entity.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(entity => entity.TotalAmount)
            .IsRequired();

        builder.Property(entity => entity.RemainingAmount)
            .IsRequired();

        builder.Property(entity => entity.CarId);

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
            .WithMany(entity => entity.CarDues)
            .HasForeignKey(entity => entity.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(entity => entity.DueDate);
        builder.HasIndex(entity => entity.CarId);
    }
}
