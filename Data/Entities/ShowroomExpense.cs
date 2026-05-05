namespace AlAlamiaCars.Data.Entities;

public class ShowroomExpense : EntityBase
{
    public DateTime? ExpenseDate { get; set; } 
    public string? ExpenseType { get; set; }
    public decimal Amount { get; set; }
    public string? Notes { get; set; }
    public int? FinancialTransactionId { get; set; } 

    public FinancialTransaction? FinancialTransaction { get; set; }
}
