using System.ComponentModel.DataAnnotations.Schema;

namespace AlAlamiaCars.Data.Entities;

// هذا الكيان يمثل شريك الأقساط وهو كيان مستقل بخصائص شبيهة بشريك السيارات لكن استخدامه محصور في الأقساط فقط.
public class InstallmentPartner : AuditableSoftDeletableEntity
{
    // المعرف الأساسي لشريك الأقساط.
    public int InstallmentPartnerId { get; set; }
    // اسم شريك الأقساط.
    public string Name { get; set; } = string.Empty;
    // هاتف شريك الأقساط.
    public string? Phone { get; set; }
    // رأس المال الدفتري الخاص به.
    public decimal BookCapital { get; set; }
    // النقدية الحالية المتاحة لديه والتي يُصفّى منها حق شركاء السيارة عند بيعها بالأقساط.
    public decimal CashBalance { get; set; }
    // قيمة الأصول الحالية المسجلة عليه إن وُجدت.
    public decimal VehicleAssetBalance { get; set; }
    // المبالغ المستحقة له عند العملاء أو الغير.
    public decimal ReceivableBalance { get; set; }
    // المبالغ التي عليه للغير.
    public decimal PayableBalance { get; set; }
    // ملاحظات إدارية أو تشغيلية.
    public string? Notes { get; set; }

    // صافي حق شريك الأقساط الحالي بشكل مشتق غير مخزن.
    [NotMapped]
    public decimal CurrentEquity => CashBalance + VehicleAssetBalance + ReceivableBalance - PayableBalance;

    // كل عقود الأقساط الممولة بواسطة هذا الشريك.
    public ICollection<InstallmentContract> InstallmentContracts { get; set; } = new List<InstallmentContract>();
    // كل عمليات البيع التي اختير فيها هذا الشريك للجزء المقسط.
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    // قيود دفتر شريك الأقساط.
    public ICollection<PartnerLedgerEntry> LedgerEntries { get; set; } = new List<PartnerLedgerEntry>();
}
