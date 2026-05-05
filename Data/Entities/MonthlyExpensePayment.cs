namespace AlAlamiaCars.Data.Entities;

public class MonthlyExpensePayment : EntityBase
{
    public int MonthlyExpenseId { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    /// <summary>
    /// Cumulative amount repaid against this advance payment.
    /// </summary>
    public decimal PaidAmount { get; set; }
    public string? Notes { get; set; }
    public int? FinancialTransactionId { get; set; }

    public MonthlyExpense? MonthlyExpense { get; set; }
    public FinancialTransaction? FinancialTransaction { get; set; }
}
