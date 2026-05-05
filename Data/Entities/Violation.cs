namespace AlAlamiaCars.Data.Entities;

public class Violation : EntityBase //المخالفات
{
    public int CarId { get; set; } //معرف السيارة
    public decimal Amount { get; set; } //مبلغ المخالفة
    public DateTime ViolationDate { get; set; } //تاريخ المخالفة
    public string? Notes { get; set; } //ملاحظات
    public bool IsWithdrawn { get; set; }
    public int? FinancialTransactionId { get; set; }
    public int? WithdrawTransactionId { get; set; }

    public Car? Car { get; set; }
    public FinancialTransaction? FinancialTransaction { get; set; }
}
