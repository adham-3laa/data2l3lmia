using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class CarExpenseConfiguration : IEntityTypeConfiguration<CarExpense>
{
    public void Configure(EntityTypeBuilder<CarExpense> builder)
    {
        builder.ToTable("CarExpenses");

        builder.HasKey(entity => entity.Id);
        builder.Property(entity => entity.CarId)
            .IsRequired();

        builder.Property(entity => entity.ExpenseDate)
            .HasColumnType("date");

        builder.Property(entity => entity.ExpenseType)
            .HasMaxLength(150);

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

        builder.HasOne(entity => entity.Car)
            .WithMany(entity => entity.CarExpenses)
            .HasForeignKey(entity => entity.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(entity => entity.CarId);
        builder.HasIndex(entity => entity.ExpenseDate);
    }
}
