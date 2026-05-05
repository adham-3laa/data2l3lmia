using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class ShowroomAccountConfiguration : IEntityTypeConfiguration<ShowroomAccount>
{
    public void Configure(EntityTypeBuilder<ShowroomAccount> builder)
    {
        // اسم جدول حساب المعرض داخل قاعدة البيانات، وحتى لو كان النظام حاليًا يعمل بحساب واحد فقط فنبقيه ككيان واضح مستقل.
        builder.ToTable("ShowroomAccounts");

        // المفتاح الأساسي للحساب.
        builder.HasKey(entity => entity.ShowroomAccountId);

        // اسم الحساب إلزامي.
        builder.Property(entity => entity.Name)
            .HasMaxLength(200)
            .IsRequired();

        // رأس المال الدفتري مطلوب.
        builder.Property(entity => entity.BookCapital)
            .HasPrecision(18, 2)
            .IsRequired();

        // رصيد الكاش الحالي.
        builder.Property(entity => entity.CashBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(entity => entity.NetProfitLoss)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(entity => entity.NetExpenses)
            .HasPrecision(18, 2)
            .IsRequired();

        // رصيد الأصول الحالية.
        builder.Property(entity => entity.VehicleAssetBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        // المستحقات للمعرض.
        builder.Property(entity => entity.ReceivableBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        // الالتزامات على المعرض.
        builder.Property(entity => entity.PayableBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        // التزامات الموردين جزء مستقل واضح.
        builder.Property(entity => entity.SupplierPayableBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(entity => entity.TemporaryDepositsBalance)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(entity => entity.TemporaryViolationsBalance)
            .HasPrecision(18, 2)
            .IsRequired();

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

        // تاريخ آخر تعديل.
        builder.Property(entity => entity.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired();

        // فهرس على الحذف المنطقي.
        builder.HasIndex(entity => entity.IsDeleted);

        // منع تكرار اسم الحساب.
        builder.HasIndex(entity => entity.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
