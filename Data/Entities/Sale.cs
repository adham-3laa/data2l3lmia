using AlAlamiaCars.Data.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlAlamiaCars.Data.Entities;

public class Sale : AuditableSoftDeletableEntity
{
    // المعرف الأساسي لعملية البيع.
    public int SaleId { get; set; }
    // مرجع السيارة المباعة.
    public int CarId { get; set; }
    // تاريخ البيع.
    public DateTime? SaleDate { get; set; }
    // إجمالي سعر البيع.
    public decimal SalePrice { get; set; }
    // طريقة البيع العامة: نقدي أو آجل أو أقساط أو مختلط.
    public SaleMethod SaleMethod { get; set; }
    // اسم المشتري.
    public string? BuyerName { get; set; }
    // هاتف المشتري.
    public string? BuyerPhone { get; set; }
    // قيمة العمولة إن وجدت.
    public decimal? CommissionAmount { get; set; }
    // نوع العمولة.
    public CommissionType? CommissionType { get; set; }
    // اسم الشخص الذي حصل على العمولة.
    public string? CommissionPersonName { get; set; }
    // طريقة التعامل مع المبلغ المتبقي إن وُجد.
    public RemainingMoneySaleMethod? RemainingMoneySaleMethod { get; set; }
    // الجزء من المتبقي الذي يتحول إلى دين مباشر على المدين.
    public decimal DeferredDebtAmount { get; set; }
    // الجزء من المتبقي الذي يتحول إلى أقساط.
    public decimal InstallmentAmount { get; set; }
    // مرجع المدين الناتج عن هذا البيع عند وجود متبقٍ أو أقساط.
    public int? DebtorId { get; set; }
    // مرجع شريك الأقساط المختار إن وجد جزء مقسط.
    public int? InstallmentPartnerId { get; set; }

    // هل تم إرجاع البيع.
    public bool IsReturned { get; set; }
    // تاريخ الإرجاع.
    public DateTime? ReturnedAt { get; set; }
    // سبب الإرجاع.
    public string? ReturnReason { get; set; }
    // ملاحظات إضافية على الإرجاع.
    public string? ReturnNotes { get; set; }

    // مرجع العربون إن كانت عملية البيع مرتبطة بعربون سابق.
    public int? DepositId { get; set; }
    [ForeignKey(nameof(DepositId))]
    public CarDeposit? CarDeposit { get; set; }

    // التنقل إلى السيارة.
    public Car? Car { get; set; }
    // التنقل إلى عقد الأقساط.
    public InstallmentContract? InstallmentContract { get; set; }
    // التنقل إلى المدين.
    public Debtor? Debtor { get; set; }
    // التنقل إلى شريك الأقساط.
    public InstallmentPartner? InstallmentPartner { get; set; }
    // الديون الناتجة عن عملية البيع.
    public ICollection<Debt> Debts { get; set; } = new List<Debt>();
}
