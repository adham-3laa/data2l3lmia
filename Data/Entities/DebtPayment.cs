using AlAlamiaCars.Data.Enums;

namespace AlAlamiaCars.Data.Entities;

public class DebtPayment : EntityBase
{
    public int DebtId { get; set; }
    public DateTime PayDate { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod? Method { get; set; }
    public int? AccountId { get; set; }
    public string? Notes { get; set; }

    public Debt? Debt { get; set; }
    public FinancialAccount? Account { get; set; }
}
