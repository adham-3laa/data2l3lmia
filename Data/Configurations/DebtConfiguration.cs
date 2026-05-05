using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class DebtConfiguration : IEntityTypeConfiguration<Debt>
{
    public void Configure(EntityTypeBuilder<Debt> builder)
    {
        // اسم جدول الديون.
        builder.ToTable("Debts");

        // المفتاح الأساسي.
        builder.HasKey(entity => entity.Id);

        // نوع الدين مطلوب.
        builder.Property(entity => entity.DebtType)
            .IsRequired();

        // مرجع العميل اختياري.
        builder.Property(entity => entity.CustomerId);

        // مرجع المدين اختياري ويستخدم عند البيع الآجل أو الأقساط.
        builder.Property(entity => entity.DebtorId);

        // تاريخ بداية الدين.
        builder.Property(entity => entity.StartDate)
            .HasColumnType("date");

        // وصف الدين.
        builder.Property(entity => entity.Description)
            .HasMaxLength(500);

        // إجمالي الدين.
        builder.Property(entity => entity.TotalAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        // المسدد من الدين.
        builder.Property(entity => entity.PaidAmount)
            .HasPrecision(18, 2);

        // المتبقي من الدين.
        builder.Property(entity => entity.RemainingAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        // تاريخ الاستحقاق.
        builder.Property(entity => entity.DueDate)
            .HasColumnType("date");

        // مرجع السيارة الاختياري.
        builder.Property(entity => entity.CarId);

        // الحذف المنطقي.
        builder.Property(entity => entity.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        // تاريخ الإنشاء.
        builder.Property(entity => entity.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        // تاريخ آخر تعديل.
        builder.Property(entity => entity.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        // علاقة الدين بالعميل.
        builder.HasOne(entity => entity.Customer)
            .WithMany(entity => entity.Debts)
            .HasForeignKey(entity => entity.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة الدين بالمدين.
        builder.HasOne(entity => entity.Debtor)
            .WithMany(entity => entity.Debts)
            .HasForeignKey(entity => entity.DebtorId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة الدين بالسيارة.
        builder.HasOne(entity => entity.Car)
            .WithMany(entity => entity.Debts)
            .HasForeignKey(entity => entity.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة الدين بالبيع.
        builder.HasOne(entity => entity.Sale)
            .WithMany(entity => entity.Debts)
            .HasForeignKey(entity => entity.SaleId)
            .OnDelete(DeleteBehavior.Restrict);

        // الفهارس الأساسية للتقارير والاستعلام.
        builder.HasIndex(entity => entity.DebtType);
        builder.HasIndex(entity => entity.CustomerId);
        builder.HasIndex(entity => entity.DebtorId);
        builder.HasIndex(entity => entity.Status);
        builder.HasIndex(entity => entity.DueDate);
        builder.HasIndex(entity => entity.CarId);
        builder.HasIndex(entity => entity.SaleId);
    }
}
