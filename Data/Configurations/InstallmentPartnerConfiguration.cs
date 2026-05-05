using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class InstallmentPartnerConfiguration : IEntityTypeConfiguration<InstallmentPartner>
{
    public void Configure(EntityTypeBuilder<InstallmentPartner> builder)
    {
        // اسم جدول شركاء الأقساط داخل قاعدة البيانات.
        builder.ToTable("InstallmentPartners");

        // المفتاح الأساسي للجدول.
        builder.HasKey(entity => entity.InstallmentPartnerId);

        // اسم شريك الأقساط إلزامي.
        builder.Property(entity => entity.Name)
            .HasMaxLength(200)
            .IsRequired();

        // الهاتف اختياري.
        builder.Property(entity => entity.Phone)
            .HasMaxLength(50);

        // رأس المال الدفتري مطلوب وبدقة مالية.
        builder.Property(entity => entity.BookCapital)
            .HasPrecision(18, 2)
            .IsRequired();

        // الكاش الحالي مطلوب لأنه مصدر تصفية حقوق شركاء السيارة عند التقسيط.
        builder.Property(entity => entity.CashBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        // رصيد الأصول الحالية.
        builder.Property(entity => entity.VehicleAssetBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        // المستحقات له.
        builder.Property(entity => entity.ReceivableBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        // الالتزامات عليه.
        builder.Property(entity => entity.PayableBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        // الملاحظات إضافية.
        builder.Property(entity => entity.Notes)
            .HasMaxLength(1000);

        // الحذف المنطقي.
        builder.Property(entity => entity.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        // تاريخ الإنشاء.
        builder.Property(entity => entity.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        // تاريخ التعديل.
        builder.Property(entity => entity.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        // فهرس للحذف المنطقي.
        builder.HasIndex(entity => entity.IsDeleted);

        // منع تكرار الاسم.
        builder.HasIndex(entity => entity.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
