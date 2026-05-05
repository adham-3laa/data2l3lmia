using System.ComponentModel.DataAnnotations.Schema;

namespace AlAlamiaCars.Data.Entities;

// هذا الكيان يمثل حساب المعرض التشغيلي كوحدة مستقلة عن شركاء السيارات وشريك الأقساط.
public class ShowroomAccount : AuditableSoftDeletableEntity
{
    // المعرف الأساسي لحساب المعرض.
    public int ShowroomAccountId { get; set; }
    // اسم الحساب.
    public string Name { get; set; } = string.Empty;
    // رأس المال الدفتري للحساب.
    public decimal BookCapital { get; set; }
    // النقدية المتاحة في حساب المعرض.
    // هذا الرصيد يمثل إجمالي كاش شركاء حساب المعرض مجتمعين،
    // وليس لكل ShowroomAccountPartner رصيد كاش مستقل داخل الخزنة.
    public decimal CashBalance { get; set; }
    public decimal NetProfitLoss { get; set; }
    public decimal NetExpenses { get; set; }
    // قيمة الأصول الحالية المرتبطة بسيارات المعرض.
    public decimal VehicleAssetBalance { get; set; }
    // إجمالي المستحقات للمعرض.
    public decimal ReceivableBalance { get; set; }
    // إجمالي الالتزامات على المعرض.
    public decimal PayableBalance { get; set; }
    // الجزء الخاص بالموردين من التزامات المعرض.
    public decimal SupplierPayableBalance { get; set; }
    public decimal TemporaryDepositsBalance { get; set; }
    public decimal TemporaryViolationsBalance { get; set; }
    // ملاحظات إضافية على الحساب.
    public string? Notes { get; set; }

    // صافي حق الحساب الحالي بشكل مشتق وغير مخزن.
    [NotMapped]
    public decimal OwnedCashBalance => CashBalance - TemporaryDepositsBalance - TemporaryViolationsBalance;

    [NotMapped]
    public decimal CurrentEquity => OwnedCashBalance + VehicleAssetBalance + ReceivableBalance - PayableBalance;

    [NotMapped]
    public decimal LiquidationCapital => BookCapital + NetProfitLoss - NetExpenses;

    // شركاء حساب المعرض.
    public ICollection<ShowroomAccountPartner> Partners { get; set; } = new List<ShowroomAccountPartner>();
    // قيود دفتر الحساب.
    public ICollection<PartnerLedgerEntry> LedgerEntries { get; set; } = new List<PartnerLedgerEntry>();
}
