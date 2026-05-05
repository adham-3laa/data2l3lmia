using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class ShowroomExpenseConfiguration : IEntityTypeConfiguration<ShowroomExpense>
{
    public void Configure(EntityTypeBuilder<ShowroomExpense> builder)
    {
        builder.ToTable("ShowroomExpenses");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.ExpenseDate)
            .HasColumnType("date");

        builder.Property(entity => entity.ExpenseType)
            .HasMaxLength(200);

        builder.Property(entity => entity.Amount)
            .IsRequired();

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

        builder.HasIndex(entity => entity.ExpenseDate);
        builder.HasIndex(entity => entity.ExpenseType);

        builder.HasOne(entity => entity.FinancialTransaction)
            .WithMany()
            .HasForeignKey(entity => entity.FinancialTransactionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
