using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class PartnerInvestmentConfiguration : IEntityTypeConfiguration<PartnerInvestment>
{
    public void Configure(EntityTypeBuilder<PartnerInvestment> builder)
    {
        // اسم جدول استثمارات شركاء السيارات في السيارات.
        builder.ToTable(
            "PartnerInvestments",
            tableBuilder => tableBuilder.HasCheckConstraint(
                "CK_PartnerInvestments_SharePercent",
                "[SharePercent] >= 0 AND [SharePercent] <= 100"));

        // المفتاح الأساسي لسجل الاستثمار.
        builder.HasKey(entity => entity.InvestmentId);

        // مرجع الشريك إلزامي.
        builder.Property(entity => entity.CarPartnerId)
            .IsRequired();

        // مرجع السيارة إلزامي.
        builder.Property(entity => entity.CarId)
            .IsRequired();

        // مبلغ الاستثمار إلزامي وبدقة مالية.
        builder.Property(entity => entity.InvestedAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        // نسبة الشريك في السيارة مطلوبة وبدقة أعلى للكسور.
        builder.Property(entity => entity.SharePercent)
            .HasPrecision(9, 6)
            .IsRequired();

        // حالة الاستثمار مطلوبة.
        builder.Property(entity => entity.Status)
            .IsRequired();

        // الحذف المنطقي افتراضيًا false.
        builder.Property(entity => entity.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        // تاريخ الإنشاء.
        builder.Property(entity => entity.CreatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        // تاريخ آخر تحديث.
        builder.Property(entity => entity.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        // ربط سجل الاستثمار بشريك السيارات مع منع الحذف التتابعي.
        builder.HasOne(entity => entity.CarPartner)
            .WithMany(entity => entity.PartnerInvestments)
            .HasForeignKey(entity => entity.CarPartnerId)
            .OnDelete(DeleteBehavior.Restrict);

        // ربط سجل الاستثمار بالسيارة مع منع الحذف التتابعي.
        builder.HasOne(entity => entity.Car)
            .WithMany(entity => entity.PartnerInvestments)
            .HasForeignKey(entity => entity.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        // فهرس للاستعلام حسب الشريك.
        builder.HasIndex(entity => entity.CarPartnerId);

        // فهرس للاستعلام حسب السيارة.
        builder.HasIndex(entity => entity.CarId);

        // فهرس مركب لمتابعة استثمارات السيارة حسب الحالة.
        builder.HasIndex(entity => new { entity.CarId, entity.Status });

        // منع تسجيل نفس الشريك مرتين على نفس السيارة في السجلات الفعالة.
        builder.HasIndex(entity => new { entity.CarPartnerId, entity.CarId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
