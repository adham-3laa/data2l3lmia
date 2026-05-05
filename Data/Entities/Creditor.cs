using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AlAlamiaCars.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace AlAlamiaCars.Data.Entities;

/// <summary>
/// الدائنون — مورّد/جهة المعرض مدين لها
/// </summary>
public class Creditor : EntityBase
{
    
    public int? CarId { get; set; }

    [ForeignKey(nameof(CarId))]
    [DeleteBehavior(DeleteBehavior.SetNull)]
    public Car? Car { get; set; }

    public DateTime? Date { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;           // اسم الدائن / المورد

    [Required, MaxLength(500)]
    public string Description { get; set; } = string.Empty;    // البيان (اسم السيارة + كود)

    [Required]
    public decimal TotalAmount { get; set; }                   // إجمالي المبلغ

    public decimal PaidAmount { get; set; } = 0;               // المسدد

    public DateTime? DueDate { get; set; }                     // تاريخ الاستحقاق

    [NotMapped]
    public decimal RemainingAmount => TotalAmount - PaidAmount;

   
    [NotMapped]
    public SettlementStatus Status => PaidAmount >= TotalAmount ? SettlementStatus.Paid
        : PaidAmount > 0 ? SettlementStatus.Partial
        : SettlementStatus.Unpaid;

    public ICollection<CreditorPayment> Payments { get; set; } = new List<CreditorPayment>();
}
