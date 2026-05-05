using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AlAlamiaCars.Data.Enums;

namespace AlAlamiaCars.Data.Entities;

/// <summary>
/// المدينون — عميل اشترى سيارة بالأجل أو الأقساط
/// </summary>
public class Debtor : EntityBase
{
    [Required]
    public DateTime Date { get; set; }

    [MaxLength(50)]
    public string? Code { get; set; } // كود العميل

    [Required, MaxLength(200)]
    public string CustomerName { get; set; } = string.Empty; // اسم العميل

    [Required, MaxLength(500)]
    public string Description { get; set; } = string.Empty; // البيان

    [MaxLength(50)]
    public string? PhoneNumber { get; set; } // تليفون

    [Required]
    public decimal TotalAmount { get; set; } // المبلغ الكلي

    public decimal PaidAmount { get; set; } = 0; // المسدد

    public DateTime? DueDate { get; set; } // موعد السداد

    // المبلغ المتبقي بشكل مشتق وغير مخزن.
    [NotMapped]
    public decimal RemainingAmount => TotalAmount - PaidAmount;

    // حالة السداد بشكل مشتق وغير مخزن.
    [NotMapped]
    public SettlementStatus Status => PaidAmount >= TotalAmount ? SettlementStatus.Paid
        : PaidAmount > 0 ? SettlementStatus.Partial
        : SettlementStatus.Unpaid;

    // سجل المدفوعات.
    public ICollection<DebtorPayment> Payments { get; set; } = new List<DebtorPayment>();
    // الديون المرتبطة بهذا المدين.
    public ICollection<Debt> Debts { get; set; } = new List<Debt>();
    // عمليات البيع التي خرج منها هذا المدين.
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    // عقود الأقساط الخاصة بهذا المدين.
    public ICollection<InstallmentContract> InstallmentContracts { get; set; } = new List<InstallmentContract>();
}
