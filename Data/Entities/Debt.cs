using AlAlamiaCars.Data.Enums;

namespace AlAlamiaCars.Data.Entities;

public class Debt : EntityBase //الديون
{
    public DebtType DebtType { get; set; } //نوع الدين
    public DateTime? StartDate { get; set; } //تاريخ البدء
    public string? Description { get; set; } //الوصف
    public decimal TotalAmount { get; set; } //المبلغ الكلي
    public decimal? PaidAmount { get; set; } //المبلغ المدفوع
    public decimal RemainingAmount { get; set; } //المبلغ المتبقي
    public DateTime? DueDate { get; set; } //تاريخ الاستحقاق
    public DebtStatus? Status { get; set; } //حالة الدين
    public int? CarId { get; set; } //معرف السيارة
    public int? SaleId { get; set; } //معرف البيع
    public int? CustomerId { get; set; } //معرف العميل
    public int? DebtorId { get; set; } //معرف المدين لو الدين على Debtor

    public Customer? Customer { get; set; }
    public Car? Car { get; set; }
    public Sale? Sale { get; set; }
    public Debtor? Debtor { get; set; }
    public ICollection<DebtPayment> DebtPayments { get; set; } = new List<DebtPayment>();
}
