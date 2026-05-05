using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class MonthlyExpenseConfiguration : IEntityTypeConfiguration<MonthlyExpense>
{
    public void Configure(EntityTypeBuilder<MonthlyExpense> builder)
    {
        builder.ToTable("MonthlyExpenses");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(entity => entity.Amount)
            .IsRequired();

        builder.Property(entity => entity.ExpenseType)
            .HasMaxLength(200);

        builder.Property(entity => entity.DueDay)
            .IsRequired();

        builder.Property(entity => entity.Notes)
            .HasMaxLength(1000);

        builder.Property(entity => entity.LastCollectedDate)
            .HasColumnType("datetime2");

        builder.Property(entity => entity.AdvanceAmount)
            .IsRequired()
            .HasDefaultValue(0m);

        builder.Property(entity => entity.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(entity => entity.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(entity => entity.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.HasIndex(entity => entity.DueDay);
        builder.HasIndex(entity => entity.ExpenseType);
    }
}
