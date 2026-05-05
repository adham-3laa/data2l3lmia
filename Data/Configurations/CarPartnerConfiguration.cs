using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class CarPartnerConfiguration : IEntityTypeConfiguration<CarPartner>
{
    public void Configure(EntityTypeBuilder<CarPartner> builder)
    {
        // اسم جدول شركاء السيارات داخل قاعدة البيانات.
        builder.ToTable("CarPartners");

        // المفتاح الأساسي للجدول.
        builder.HasKey(entity => entity.CarPartnerId);

        // اسم الشريك إلزامي ومحدود الطول.
        builder.Property(entity => entity.Name)
            .HasMaxLength(200)
            .IsRequired();

        // الهاتف اختياري لكن بطول مناسب.
        builder.Property(entity => entity.Phone)
            .HasMaxLength(50);

        // رأس المال الدفتري يُخزَّن بدقة مالية واضحة.
        builder.Property(entity => entity.BookCapital)
            .HasPrecision(18, 2)
            .IsRequired();

        // الكاش الحالي مطلوب لأنه جزء أساسي من صافي الحق.
        builder.Property(entity => entity.CashBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(entity => entity.NetProfitLoss)
            .HasPrecision(18, 2)
            .IsRequired();

        // قيمة الأصول الحالية مطلوبة.
        builder.Property(entity => entity.VehicleAssetBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        // المستحقات له مطلوبة.
        builder.Property(entity => entity.ReceivableBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        // الالتزامات عليه مطلوبة.
        builder.Property(entity => entity.PayableBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        // الملاحظات اختيارية.
        builder.Property(entity => entity.Notes)
            .HasMaxLength(1000);

        // تفعيل الحذف المنطقي افتراضيًا على false.
        builder.Property(entity => entity.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        // حفظ تاريخ الإنشاء.
        builder.Property(entity => entity.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        // حفظ تاريخ آخر تعديل.
        builder.Property(entity => entity.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        // فهرس لتحسين الأداء مع الحذف المنطقي.
        builder.HasIndex(entity => entity.IsDeleted);

        // منع تكرار اسم الشريك بين السجلات غير المحذوفة منطقيًا.
        builder.HasIndex(entity => entity.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
