public class InstallmentPayment : AuditableSoftDeletableEntity
{
    public int PaymentId { get; set; } 
    public int ContractId { get; set; }
    
    // ربط الدفعة بقسط محدد (اختياري حسب منطق الشغل عندك)
    public int? InstallmentScheduleItemId { get; set; } 
    
    // ربط الدفعة بالخزنة أو البنك اللي استلمت الفلوس
    public int FinancialAccountId { get; set; }

    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; } // المبلغ الأساسي
    public decimal PenaltyAmount { get; set; } // أي غرامات تم تحصيلها في هذه الدفعة
    
    public PaymentMethod? Method { get; set; }
    public string? ReceiptNo { get; set; } // رقم إيصال ورقي
    public string? Notes { get; set; }

    // العلاقات
    public virtual InstallmentContract? InstallmentContract { get; set; }
    public virtual InstallmentScheduleItem? InstallmentScheduleItem { get; set; }
    public virtual FinancialAccount? FinancialAccount { get; set; }
}
