namespace AlAlamiaCars.Data.Entities;

public class CarExpense : EntityBase
{
    public int CarId { get; set; }
    public DateTime? ExpenseDate { get; set; }
    public string? ExpenseType { get; set; }
    public decimal Amount { get; set; }
    public string? Notes { get; set; }

    public Car? Car { get; set; }
}
