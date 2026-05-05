using System.ComponentModel.DataAnnotations.Schema;

namespace AlAlamiaCars.Data.Entities;

// هذا الكيان يمثل شريك السيارات الذي يدخل مستثمرًا في سيارة أو أكثر.
public class CarPartner : AuditableSoftDeletableEntity
{
    // المعرف الأساسي لشريك السيارات.
    public int CarPartnerId { get; set; }
    // اسم الشريك كما يظهر في النظام.
    public string Name { get; set; } = string.Empty;
    // هاتف الشريك للتواصل أو للعرض في التقارير.
    public string? Phone { get; set; }
    // رأس المال الدفتري الثابت الذي لا يتغير إلا عند الإيداع أو السحب أو تسوية الأرباح والخسائر.
    public decimal BookCapital { get; set; }
    // الرصيد النقدي الحالي الموجود فعليًا لهذا الشريك.
    public decimal CashBalance { get; set; }
    public decimal NetProfitLoss { get; set; }
    // قيمة الأصول الحالية الخاصة به داخل السيارات.
    public decimal VehicleAssetBalance { get; set; }
    // إجمالي المبالغ المستحقة له عند الغير.
    public decimal ReceivableBalance { get; set; }
    // إجمالي المبالغ التي عليه للغير.
    public decimal PayableBalance { get; set; }
    // ملاحظات إضافية على الشريك.
    public string? Notes { get; set; }

    // هذه القيمة مشتقة داخل الكود فقط ولا تُخزَّن في قاعدة البيانات، وتمثل صافي حق الشريك الحالي.
    [NotMapped]
    public decimal CurrentEquity => CashBalance + VehicleAssetBalance + ReceivableBalance - PayableBalance;

    [NotMapped]
    public decimal LiquidationCapital => BookCapital + NetProfitLoss;

    // الاستثمارات التي دخل بها هذا الشريك في السيارات.
    public ICollection<PartnerInvestment> PartnerInvestments { get; set; } = new List<PartnerInvestment>();
    // قيود دفتر هذا الشريك.
    public ICollection<PartnerLedgerEntry> LedgerEntries { get; set; } = new List<PartnerLedgerEntry>();
}
