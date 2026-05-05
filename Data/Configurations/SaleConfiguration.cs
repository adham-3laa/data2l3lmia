using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        // اسم جدول عمليات البيع مع قيود صحة توزع المبلغ المتبقي بين الدين والأقساط.
        builder.ToTable(
            "Sales",
            tableBuilder =>
            {
                // يمنع تخزين قيم سالبة للمبلغ المؤجل أو المقسط.
                tableBuilder.HasCheckConstraint(
                    "CK_Sales_RemainingAmounts_NonNegative",
                    "[DeferredDebtAmount] >= 0 AND [InstallmentAmount] >= 0");
                // يضمن أن شريك الأقساط لا يُحفظ إلا إذا وُجد جزء مقسط فعلاً.
                tableBuilder.HasCheckConstraint(
                    "CK_Sales_InstallmentPartner_WhenInstallmentExists",
                    "(([InstallmentAmount] = 0 AND [InstallmentPartnerId] IS NULL) OR ([InstallmentAmount] > 0 AND [InstallmentPartnerId] IS NOT NULL))");
                // يضمن أن وجود متبقٍ يستلزم مدينًا وطريقة سداد متبقٍ، وعدم وجود متبقٍ يلغي هذين الحقلين.
                tableBuilder.HasCheckConstraint(
                    "CK_Sales_Debtor_WhenRemainingExists",
                    "((([DeferredDebtAmount] + [InstallmentAmount]) = 0 AND [DebtorId] IS NULL AND [RemainingMoneySaleMethod] IS NULL) OR (([DeferredDebtAmount] + [InstallmentAmount]) > 0 AND [DebtorId] IS NOT NULL AND [RemainingMoneySaleMethod] IS NOT NULL))");
            });

        // المفتاح الأساسي للبيع.
        builder.HasKey(entity => entity.SaleId);

        // السيارة المباعة مطلوبة.
        builder.Property(entity => entity.CarId)
            .IsRequired();

        // تاريخ البيع.
        builder.Property(entity => entity.SaleDate)
            .HasColumnType("date");

        // سعر البيع مطلوب وبدقة مالية.
        builder.Property(entity => entity.SalePrice)
            .HasPrecision(18, 2)
            .IsRequired();

        // طريقة البيع العامة مطلوبة.
        builder.Property(entity => entity.SaleMethod)
            .IsRequired();

        // اسم المشتري اختياري.
        builder.Property(entity => entity.BuyerName)
            .HasMaxLength(200);

        // هاتف المشتري اختياري.
        builder.Property(entity => entity.BuyerPhone)
            .HasMaxLength(50);

        // نوع العمولة اختياري.
        builder.Property(entity => entity.CommissionType);

        // اسم صاحب العمولة اختياري.
        builder.Property(entity => entity.CommissionPersonName)
            .HasMaxLength(200);

        // مبلغ العمولة بدقة مالية.
        builder.Property(entity => entity.CommissionAmount)
            .HasPrecision(18, 2);

        // طريقة سداد المتبقي إن وُجد.
        builder.Property(entity => entity.RemainingMoneySaleMethod);

        // الجزء المؤجل كدين مباشر.
        builder.Property(entity => entity.DeferredDebtAmount)
            .HasPrecision(18, 2)
            .HasDefaultValue(0m)
            .IsRequired();

        // الجزء المقسط.
        builder.Property(entity => entity.InstallmentAmount)
            .HasPrecision(18, 2)
            .HasDefaultValue(0m)
            .IsRequired();

        // مرجع المدين اختياري في البيع النقدي الكامل.
        builder.Property(entity => entity.DebtorId);

        // مرجع شريك الأقساط اختياري ويتفعل منطقيًا فقط عند التقسيط.
        builder.Property(entity => entity.InstallmentPartnerId);

        // الحذف المنطقي.
        builder.Property(entity => entity.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        // علم الإرجاع الافتراضي.
        builder.Property(entity => entity.IsReturned)
            .IsRequired()
            .HasDefaultValue(false);

        // تاريخ الإرجاع.
        builder.Property(entity => entity.ReturnedAt)
            .HasColumnType("datetime2");

        // سبب الإرجاع.
        builder.Property(entity => entity.ReturnReason)
            .HasMaxLength(500);

        // ملاحظات الإرجاع.
        builder.Property(entity => entity.ReturnNotes)
            .HasMaxLength(1000);

        // تاريخ الإنشاء.
        builder.Property(entity => entity.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        // تاريخ آخر تحديث.
        builder.Property(entity => entity.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        // علاقة البيع بالسيارة.
        builder.HasOne(entity => entity.Car)
            .WithMany(entity => entity.Sales)
            .HasForeignKey(entity => entity.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة البيع بالمدين.
        builder.HasOne(entity => entity.Debtor)
            .WithMany(entity => entity.Sales)
            .HasForeignKey(entity => entity.DebtorId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة البيع بشريك الأقساط.
        builder.HasOne(entity => entity.InstallmentPartner)
            .WithMany(entity => entity.Sales)
            .HasForeignKey(entity => entity.InstallmentPartnerId)
            .OnDelete(DeleteBehavior.Restrict);

        // فهرس حسب تاريخ البيع.
        builder.HasIndex(entity => entity.SaleDate);

        // فهرس يمنع وجود أكثر من بيع فعال لنفس السيارة.
        builder.HasIndex(entity => entity.CarId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0 AND [IsReturned] = 0");

        // فهرس حسب المدين.
        builder.HasIndex(entity => entity.DebtorId);

        // فهرس حسب شريك الأقساط.
        builder.HasIndex(entity => entity.InstallmentPartnerId);
    }
}
