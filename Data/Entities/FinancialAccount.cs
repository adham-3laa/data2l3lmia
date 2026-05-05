namespace AlAlamiaCars.Data.Entities;

public class FinancialAccount : EntityBase
{
    public string Name { get; set; } = string.Empty; // اسم الحساب (مثلاً: بنك مصر، خزينة المحل)
    public int AccountType { get; set; } // نوع الحساب (0: كاش، 1: بنك)
    
    // بيانات اختيارية في حال كان الحساب "بنكي"
    public string? BankName { get; set; }
    public string? AccountNumber { get; set; }
    public string? Branch { get; set; }
    
    public decimal OpeningBalance { get; set; } // الرصيد الافتتاحي
    public decimal CurrentBalance { get; set; } // الرصيد الحالي (يتم تحديثه مع كل عملية)
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    // NOTE:
    // Final ownership of bank accounts between ShowroomAccount and ShowroomAccountPartner
    // is still pending clarification from the client, so no final foreign-key model is
    // enforced here yet.

    // العلاقات
    public virtual ICollection<FinancialTransaction> Transactions { get; set; } = new List<FinancialTransaction>();
    public virtual ICollection<PartnerLedgerEntry> PartnerLedgerEntries { get; set; } = new List<PartnerLedgerEntry>();
    public virtual ICollection<DebtPayment> DebtPayments { get; set; } = new List<DebtPayment>();
    public virtual ICollection<CarDeposit> CarDeposits { get; set; } = new List<CarDeposit>();
    public virtual ICollection<ExternalAdvance> ExternalAdvances { get; set; } = new List<ExternalAdvance>();
}
