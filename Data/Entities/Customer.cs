namespace AlAlamiaCars.Data.Entities;

public class Customer : EntityBase //العملاء
{
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }

    // الحركات المالية المرتبطة بالعميل إن استُخدم كطرف مقابل.
    public ICollection<FinancialTransaction> Transactions { get; set; } = new List<FinancialTransaction>();
    // الديون المرتبطة بهذا العميل عندما يُستخدم كعميل عام وليس كـ Debtor.
    public ICollection<Debt> Debts { get; set; } = new List<Debt>();
    // العربون المدفوع بواسطة العميل.
    public ICollection<CarDeposit> CarDeposits { get; set; } = new List<CarDeposit>();
}
