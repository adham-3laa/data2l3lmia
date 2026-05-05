using AlAlamiaCars.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAlamiaCars.Data.Configurations;

public class PartnerLedgerEntryConfiguration : IEntityTypeConfiguration<PartnerLedgerEntry>
{
    public void Configure(EntityTypeBuilder<PartnerLedgerEntry> builder)
    {
        // اسم جدول قيود دفتر الشركاء والحسابات مع قيد يضمن ارتباط القيد بمالك واحد صحيح فقط.
        builder.ToTable(
            "PartnerLedgerEntries",
            tableBuilder =>
            {
                tableBuilder.HasCheckConstraint(
                    "CK_PartnerLedgerEntries_ValidOwner",
                    "(([OwnerType] = 1 AND [CarPartnerId] IS NOT NULL AND [ShowroomAccountId] IS NULL AND [ShowroomAccountPartnerId] IS NULL AND [InstallmentPartnerId] IS NULL) " +
                    "OR ([OwnerType] = 2 AND [CarPartnerId] IS NULL AND [ShowroomAccountId] IS NOT NULL AND [ShowroomAccountPartnerId] IS NULL AND [InstallmentPartnerId] IS NULL) " +
                    "OR ([OwnerType] = 3 AND [CarPartnerId] IS NULL AND [ShowroomAccountId] IS NULL AND [ShowroomAccountPartnerId] IS NOT NULL AND [InstallmentPartnerId] IS NULL) " +
                    "OR ([OwnerType] = 4 AND [CarPartnerId] IS NULL AND [ShowroomAccountId] IS NULL AND [ShowroomAccountPartnerId] IS NULL AND [InstallmentPartnerId] IS NOT NULL))");

                tableBuilder.HasCheckConstraint(
                    "CK_PartnerLedgerEntries_ShowroomPartner_AllowedTypes",
                    "([OwnerType] <> 3 OR [Type] IN (0, 1, 29, 30))");

                tableBuilder.HasCheckConstraint(
                    "CK_PartnerLedgerEntries_BankAccountConsistency",
                    "(([PaymentMethod] IS NULL AND [FinancialAccountId] IS NULL) " +
                    "OR ([PaymentMethod] = 0 AND [FinancialAccountId] IS NULL) " +
                    "OR ([PaymentMethod] = 1 AND [FinancialAccountId] IS NOT NULL))");
            });

        // المفتاح الأساسي للقيد.
        builder.HasKey(entity => entity.LedgerEntryId);

        // نوع مالك القيد مطلوب.
        builder.Property(entity => entity.OwnerType)
            .IsRequired();

        // تاريخ القيد مطلوب ويُخزن كتاريخ فقط.
        builder.Property(entity => entity.EntryDate)
            .HasColumnType("date")
            .IsRequired();

        // نوع القيد مطلوب.
        builder.Property(entity => entity.Type)
            .IsRequired();

        // مبلغ القيد مطلوب.
        builder.Property(entity => entity.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        // اتجاه القيد مطلوب ويُحفظ كرقم صحيح.
        builder.Property(entity => entity.Direction)
            .HasConversion<int>()
            .IsRequired();

        // اسم منشئ القيد اختياري.
        builder.Property(entity => entity.CreatedBy)
            .HasMaxLength(200);

        builder.Property(entity => entity.PaymentMethod);

        builder.Property(entity => entity.FinancialAccountId);

        // مفتاح منع التكرار اختياري.
        builder.Property(entity => entity.IdempotencyKey)
            .HasMaxLength(100);

        // معرف المرجع النصي اختياري.
        builder.Property(entity => entity.ReferenceId)
            .HasMaxLength(50);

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

        // علاقة القيد بشريك السيارات إن كان هو المالك.
        builder.HasOne(entity => entity.CarPartner)
            .WithMany(entity => entity.LedgerEntries)
            .HasForeignKey(entity => entity.CarPartnerId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة القيد بحساب المعرض إن كان هو المالك.
        builder.HasOne(entity => entity.ShowroomAccount)
            .WithMany(entity => entity.LedgerEntries)
            .HasForeignKey(entity => entity.ShowroomAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة القيد بشريك حساب المعرض إن كان هو المالك.
        builder.HasOne(entity => entity.ShowroomAccountPartner)
            .WithMany(entity => entity.LedgerEntries)
            .HasForeignKey(entity => entity.ShowroomAccountPartnerId)
            .OnDelete(DeleteBehavior.Restrict);

        // علاقة القيد بشريك الأقساط إن كان هو المالك.
        builder.HasOne(entity => entity.InstallmentPartner)
            .WithMany(entity => entity.LedgerEntries)
            .HasForeignKey(entity => entity.InstallmentPartnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.FinancialAccount)
            .WithMany(entity => entity.PartnerLedgerEntries)
            .HasForeignKey(entity => entity.FinancialAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        // فهرس حسب شريك السيارات.
        builder.HasIndex(entity => entity.CarPartnerId);

        // فهرس حسب حساب المعرض.
        builder.HasIndex(entity => entity.ShowroomAccountId);

        // فهرس حسب شريك حساب المعرض.
        builder.HasIndex(entity => entity.ShowroomAccountPartnerId);

        // فهرس حسب شريك الأقساط.
        builder.HasIndex(entity => entity.InstallmentPartnerId);

        // فهرس حسب الحساب البنكي المرجعي.
        builder.HasIndex(entity => entity.FinancialAccountId);

        // فهرس مركب للتقارير حسب نوع المالك والتاريخ.
        builder.HasIndex(entity => new { entity.OwnerType, entity.EntryDate });

        // فهرس حسب نوع القيد.
        builder.HasIndex(entity => entity.Type);

        // منع تكرار نفس القيد لشريك السيارات عند وجود idempotency key.
        builder.HasIndex(entity => new { entity.CarPartnerId, entity.IdempotencyKey })
            .IsUnique()
            .HasFilter("[CarPartnerId] IS NOT NULL AND [IdempotencyKey] IS NOT NULL");

        // منع تكرار نفس القيد لحساب المعرض عند وجود idempotency key.
        builder.HasIndex(entity => new { entity.ShowroomAccountId, entity.IdempotencyKey })
            .IsUnique()
            .HasFilter("[ShowroomAccountId] IS NOT NULL AND [IdempotencyKey] IS NOT NULL");

        // منع تكرار نفس القيد لشريك حساب المعرض عند وجود idempotency key.
        builder.HasIndex(entity => new { entity.ShowroomAccountPartnerId, entity.IdempotencyKey })
            .IsUnique()
            .HasFilter("[ShowroomAccountPartnerId] IS NOT NULL AND [IdempotencyKey] IS NOT NULL");

        // منع تكرار نفس القيد لشريك الأقساط عند وجود idempotency key.
        builder.HasIndex(entity => new { entity.InstallmentPartnerId, entity.IdempotencyKey })
            .IsUnique()
            .HasFilter("[InstallmentPartnerId] IS NOT NULL AND [IdempotencyKey] IS NOT NULL");
    }
}
