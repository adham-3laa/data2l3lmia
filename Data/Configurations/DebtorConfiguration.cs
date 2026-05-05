using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class DebtorConfiguration : IEntityTypeConfiguration<Debtor>
{
    public void Configure(EntityTypeBuilder<Debtor> builder)
    {
        // اسم جدول المدينين.
        builder.ToTable("Debtors");

        // المفتاح الأساسي.
        builder.HasKey(e => e.Id);

        // اسم العميل المدين مطلوب.
        builder.Property(e => e.CustomerName)
            .IsRequired()
            .HasMaxLength(200);

        // البيان مطلوب.
        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(500);

        // الكود اختياري.
        builder.Property(e => e.Code)
            .HasMaxLength(50);

        // رقم الهاتف اختياري.
        builder.Property(e => e.PhoneNumber)
            .HasMaxLength(50);

        // إجمالي المبلغ.
        builder.Property(e => e.TotalAmount)
            .HasPrecision(18, 2);

        // المبلغ المسدد.
        builder.Property(e => e.PaidAmount)
            .HasDefaultValue(0)
            .HasPrecision(18, 2);

        // ربط المدين بسجل مدفوعاته.
        builder.HasMany(e => e.Payments)
            .WithOne(p => p.Debtor)
            .HasForeignKey(p => p.DebtorId)
            .OnDelete(DeleteBehavior.Cascade);

        // ربط المدين بديونه.
        builder.HasMany(e => e.Debts)
            .WithOne(d => d.Debtor)
            .HasForeignKey(d => d.DebtorId)
            .OnDelete(DeleteBehavior.Restrict);

        // ربط المدين بعقود الأقساط.
        builder.HasMany(e => e.InstallmentContracts)
            .WithOne(c => c.Debtor)
            .HasForeignKey(c => c.DebtorId)
            .OnDelete(DeleteBehavior.Restrict);

        // ربط المدين بعمليات البيع ذات المتبقي أو الأقساط.
        builder.HasMany(e => e.Sales)
            .WithOne(s => s.Debtor)
            .HasForeignKey(s => s.DebtorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
