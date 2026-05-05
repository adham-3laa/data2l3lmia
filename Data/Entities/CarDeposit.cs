using AlAlamiaCars.Data.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlAlamiaCars.Data.Entities;

public class CarDeposit : EntityBase
{
    public DateTime DepositDate { get; set; }
    public decimal Amount { get; set; }
    public string? CustomerName { get; set; }
    public string? Phone { get; set; }
    public string? Description { get; set; }
    public decimal? WithdrawnAmount { get; set; } // المبلغ المسحوب
    public decimal RemainingAmount { get; set; } // المبلغ المتبقي
    public int? CarId { get; set; }
    public string? Notes { get; set; }
    public int? AccountId { get; set; }
    public bool IsWithdrawn { get; set; }
    public DepositStatus Status { get; set; } = DepositStatus.Active;
    public int? LinkedSaleId { get; set; }

    public Car? Car { get; set; }
    public FinancialAccount? Account { get; set; }

    [ForeignKey(nameof(LinkedSaleId))]
    public Sale? LinkedSale { get; set; }
}
