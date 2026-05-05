using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public sealed class ShowroomAccountPartnerConfiguration : IEntityTypeConfiguration<ShowroomAccountPartner>
{
    public void Configure(EntityTypeBuilder<ShowroomAccountPartner> builder)
    {
        // اسم جدول شركاء حساب المعرض مع قيد يضمن أن نسبة الملكية بين 0 و100.
        builder.ToTable(
            "ShowroomAccountPartners",
            tableBuilder => tableBuilder.HasCheckConstraint(
                "CK_ShowroomAccountPartners_OwnershipPercentage",
                "[OwnershipPercentage] >= 0 AND [OwnershipPercentage] <= 100"));

        // المفتاح الأساسي للشريك.
        builder.HasKey(entity => entity.ShowroomAccountPartnerId);

        // مرجع حساب المعرض مطلوب لأن الشريك لا يمكن أن يوجد مستقلًا.
        builder.Property(entity => entity.ShowroomAccountId)
            .IsRequired();

        // اسم الشريك إلزامي.
        builder.Property(entity => entity.Name)
            .HasMaxLength(200)
            .IsRequired();

        // الهاتف اختياري.
        builder.Property(entity => entity.Phone)
            .HasMaxLength(50);

        // رأس المال الدفتري مطلوب.
        builder.Property(entity => entity.BookCapital)
            .HasPrecision(18, 2)
            .IsRequired();

        // نسبة الملكية مطلوبة بدقة كافية للتوزيع.
        builder.Property(entity => entity.OwnershipPercentage)
            .HasPrecision(18, 6)
            .IsRequired();

        // الشريك يكون نشطًا افتراضيًا.
        builder.Property(entity => entity.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // الملاحظات اختيارية.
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

        // تاريخ التحديث.
        builder.Property(entity => entity.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        // علاقة الشريك بحساب المعرض مع منع الحذف التتابعي.
        builder.HasOne(entity => entity.ShowroomAccount)
            .WithMany(account => account.Partners)
            .HasForeignKey(entity => entity.ShowroomAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        // فهرس حسب حساب المعرض.
        builder.HasIndex(entity => entity.ShowroomAccountId);

        // فهرس مركب للشركاء النشطين داخل الحساب.
        builder.HasIndex(entity => new { entity.ShowroomAccountId, entity.IsActive });

        // منع تكرار اسم الشريك داخل نفس حساب المعرض في السجلات غير المحذوفة.
        builder.HasIndex(entity => new { entity.ShowroomAccountId, entity.Name })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
