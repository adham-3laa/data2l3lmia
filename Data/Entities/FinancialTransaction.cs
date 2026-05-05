using AlAlamiaCars.Data.Enums;

namespace AlAlamiaCars.Data.Entities;

public class FinancialTransaction : EntityBase
{
    public int FinancialAccountId { get; set; } // الحساب اللي تمت عليه العملية
    public DateTime TransactionDate { get; set; } = DateTime.Now;
    
    // نظام المحاسبة (المدين والدائن)
    public decimal Debit { get; set; } // سحب (Money Out)
    public decimal Credit { get; set; } // إيداع (Money In)
    
    public string? Description { get; set; } // وصف العملية
    public string? ReceiptNo { get; set; } // رقم الإيصال إن وجد
    public string? Notes { get; set; }

    // للربط مع موديولات تانية (بيع، شراء، سداد ديون)
    public FinancialReferenceType? ReferenceType { get; set; } 
    public string? ReferenceId { get; set; } 
    
    // الطرف الآخر (عميل، مورد، موظف)
    public int? CounterpartyId { get; set; }
    
    // لربط عمليات التحويل بين حسابين (من حساب A إلى حساب B)
    public Guid? TransferGroupId { get; set; }

    // العلاقات
    public virtual FinancialAccount? FinancialAccount { get; set; }
}
