using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class MonthlyClosingConfiguration : IEntityTypeConfiguration<MonthlyClosing>
{
    public void Configure(EntityTypeBuilder<MonthlyClosing> builder)
    {
        builder.ToTable("MonthlyClosings");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.Period)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(entity => entity.ClosingDate)
            .HasColumnType("date");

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

        builder.HasIndex(entity => entity.Period)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(entity => entity.ClosingDate);
    }
}
