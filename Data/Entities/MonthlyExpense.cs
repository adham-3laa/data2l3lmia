namespace AlAlamiaCars.Data.Entities;

public class MonthlyExpense : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? ExpenseType { get; set; }
    public int DueDay { get; set; }
    public string? Notes { get; set; }
    public DateTime? LastCollectedDate { get; set; }
    /// <summary>
    /// Cumulative salary advance taken this month (resets each collection cycle).
    /// </summary>
    public decimal AdvanceAmount { get; set; }

    public ICollection<MonthlyExpensePayment> Payments { get; set; } = new List<MonthlyExpensePayment>();
}
