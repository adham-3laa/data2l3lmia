using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class InstallmentContractConfiguration : IEntityTypeConfiguration<InstallmentContract>
{
    public void Configure(EntityTypeBuilder<InstallmentContract> builder)
    {
        // اسم جدول عقود الأقساط.
        builder.ToTable("InstallmentContracts");

        // المفتاح الأساسي للعقد.
        builder.HasKey(entity => entity.ContractId);

        // مرجع البيع إلزامي.
        builder.Property(entity => entity.SaleId)
            .IsRequired();

        // مرجع السيارة إلزامي.
        builder.Property(entity => entity.CarId)
            .IsRequired();

        // مرجع المدين إلزامي.
        builder.Property(entity => entity.DebtorId)
            .IsRequired();

        // مرجع شريك الأقساط إلزامي.
        builder.Property(entity => entity.InstallmentPartnerId)
            .IsRequired();

        // اسم العميل النصي الاختياري.
        builder.Property(entity => entity.CustomerName)
            .HasMaxLength(200);

        // العنوان النصي الاختياري.
        builder.Property(entity => entity.Address)
            .HasMaxLength(500);

        // الهاتف النصي الاختياري.
        builder.Property(entity => entity.Phone)
            .HasMaxLength(50);

        // عدد الشهور مطلوب.
        builder.Property(entity => entity.MonthsCount)
            .IsRequired();

        // نسبة الفائدة مطلوبة.
        builder.Property(entity => entity.InterestRatePercent)
            .HasPrecision(9, 2)
            .IsRequired();

        // الدفعة المقدمة.
        builder.Property(entity => entity.DownPayment)
            .HasPrecision(18, 2)
            .IsRequired();

        // إجمالي العقد.
        builder.Property(entity => entity.ContractTotal)
            .HasPrecision(18, 2)
            .IsRequired();

        // إجمالي ما دُفع.
        builder.Property(entity => entity.PaidTotal)
            .HasPrecision(18, 2)
            .IsRequired();

        // المتبقي من العقد.
        builder.Property(entity => entity.RemainingTotal)
            .HasPrecision(18, 2)
            .IsRequired();

        // حالة العقد.
        builder.Property(entity => entity.Status)
            .IsRequired();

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

        // علاقة العقد بالسيارة.
        builder.HasOne(entity => entity.Car)
            .WithMany(entity => entity.InstallmentContracts)
            .HasForeignKey(entity => entity.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة العقد بالبيع.
        builder.HasOne(entity => entity.Sale)
            .WithOne(entity => entity.InstallmentContract)
            .HasForeignKey<InstallmentContract>(entity => entity.SaleId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة العقد بالمدين.
        builder.HasOne(entity => entity.Debtor)
            .WithMany(entity => entity.InstallmentContracts)
            .HasForeignKey(entity => entity.DebtorId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة العقد بشريك الأقساط.
        builder.HasOne(entity => entity.InstallmentPartner)
            .WithMany(entity => entity.InstallmentContracts)
            .HasForeignKey(entity => entity.InstallmentPartnerId)
            .OnDelete(DeleteBehavior.Restrict);

        // فهرس حسب البيع.
        builder.HasIndex(entity => entity.SaleId);
        // فهرس حسب السيارة.
        builder.HasIndex(entity => entity.CarId);
        // فهرس حسب الحالة.
        builder.HasIndex(entity => entity.Status);
        // فهرس حسب المدين.
        builder.HasIndex(entity => entity.DebtorId);
        // فهرس حسب شريك الأقساط.
        builder.HasIndex(entity => entity.InstallmentPartnerId);

        // منع وجود أكثر من عقد فعال لنفس البيع.
        builder.HasIndex(entity => entity.SaleId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        // قيود التحقق من القيم الرقمية والمنطقية.
        builder.ToTable(tableBuilder =>
        {
            tableBuilder.HasCheckConstraint("CK_InstallmentContracts_MonthsCount_Positive", "[MonthsCount] > 0");
            tableBuilder.HasCheckConstraint("CK_InstallmentContracts_InterestRate_NonNegative", "[InterestRatePercent] >= 0");
            tableBuilder.HasCheckConstraint("CK_InstallmentContracts_DownPayment_NonNegative", "[DownPayment] >= 0");
            tableBuilder.HasCheckConstraint("CK_InstallmentContracts_Totals_NonNegative", "[ContractTotal] >= 0 AND [PaidTotal] >= 0 AND [RemainingTotal] >= 0");
        });
    }
}
