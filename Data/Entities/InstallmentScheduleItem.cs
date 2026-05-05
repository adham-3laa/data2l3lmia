public class InstallmentScheduleItem : AuditableSoftDeletableEntity
{
    public int ScheduleItemId { get; set; }
    public int ContractId { get; set; }
    
    public DateTime DueDate { get; set; } // تاريخ الاستحقاق
    public decimal PlannedAmount { get; set; } // المبلغ المطلوب
    public decimal PaidAmount { get; set; } // ما تم دفعه لهذا القسط حتى الآن
    
    public DateTime? ActualPaidDate { get; set; } // تاريخ آخر عملية دفع تمت لهذا القسط
    public InstallmentScheduleStatus Status { get; set; } // (0: Pending, 1: Partially Paid, 2: Paid)

    public virtual InstallmentContract? InstallmentContract { get; set; }
    public virtual ICollection<InstallmentPayment> Payments { get; set; } = new List<InstallmentPayment>();
}
