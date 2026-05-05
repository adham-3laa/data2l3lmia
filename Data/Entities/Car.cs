using AlAlamiaCars.Data.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlAlamiaCars.Data.Entities;

public class Car : AuditableSoftDeletableEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CarId { get; set; }

    public string? PlateNumber { get; set; }
    public DateTime EntryDate { get; set; }
    public int? CarTypeId { get; set; }
    public int? ModelYear { get; set; }
    public int? ColorId { get; set; }
    public string? PurchasedFromName { get; set; }  //  اسم المورد
    public decimal? PurchasePrice { get; set; }
    public int? PurchaseDebtId { get; set; } // الدين الخاص بشراء السيارة من المورد
    public decimal? ExpensesTotal { get; set; }
    public decimal? CostTotal { get; set; }
    public decimal? SalePrice { get; set; }
    public decimal? PaidAmount { get; set; }
    public decimal? RemainingAmount { get; set; }
    public DateTime? SaleDate { get; set; }
    public decimal? NetProfit { get; set; }
    public CarStatus Status { get; set; }
    public CarCondition Condition { get; set; }

    // المفاتيح الأجنبية.
    public CarType? CarType { get; set; }
    public CarColor? Color { get; set; }
    public Debt? PurchaseDebt { get; set; }

    // مصروفات السيارة.
    public ICollection<CarExpense> CarExpenses { get; set; } = new List<CarExpense>();
    // عمليات البيع الخاصة بالسيارة.
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    // جميع استثمارات شركاء السيارات في هذه السيارة.
    public ICollection<PartnerInvestment> PartnerInvestments { get; set; } = new List<PartnerInvestment>();
    // عقود الأقساط المرتبطة بالسيارة.
    public ICollection<InstallmentContract> InstallmentContracts { get; set; } = new List<InstallmentContract>();
    // الديون المرتبطة بالسيارة.
    public ICollection<Debt> Debts { get; set; } = new List<Debt>();
    // العربون المرتبط بالسيارة.
    public ICollection<CarDeposit> CarDeposits { get; set; } = new List<CarDeposit>();
    // المستحقات المرتبطة بالسيارة.
    public ICollection<CarDue> CarDues { get; set; } = new List<CarDue>();
    // المخالفات الخاصة بالسيارة.
    public ICollection<Violation> Violations { get; set; } = new List<Violation>();
}
