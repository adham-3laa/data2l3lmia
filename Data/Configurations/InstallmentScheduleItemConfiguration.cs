using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class InstallmentScheduleItemConfiguration : IEntityTypeConfiguration<InstallmentScheduleItem>
{
    public void Configure(EntityTypeBuilder<InstallmentScheduleItem> builder)
    {
        builder.ToTable("InstallmentScheduleItems");

        builder.HasKey(entity => entity.ScheduleItemId);

        builder.Property(entity => entity.ContractId)
            .IsRequired();

        builder.Property(entity => entity.DueDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(entity => entity.PlannedAmount)
            .IsRequired();

        builder.Property(entity => entity.PaidAmount)
            .IsRequired();

        builder.Property(entity => entity.Status)
            .IsRequired();

        builder.Property(entity => entity.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(entity => entity.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(entity => entity.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.HasOne(entity => entity.InstallmentContract)
            .WithMany(entity => entity.InstallmentScheduleItems)
            .HasForeignKey(entity => entity.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(entity => entity.ContractId);
        builder.HasIndex(entity => new { entity.ContractId, entity.DueDate });
        builder.HasIndex(entity => entity.DueDate);
        builder.HasIndex(entity => entity.Status);

        builder.ToTable(tableBuilder =>
        {
            tableBuilder.HasCheckConstraint("CK_InstallmentScheduleItems_Amounts_NonNegative", "[PaidAmount] >= 0 AND [PlannedAmount] >= 0");
        });
    }
}
