using AlAlamiaCars.Data.Enums;

namespace AlAlamiaCars.Data.Entities;

public class Workers : EntityBase //العمال
{
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }

    public ICollection<FinancialTransaction> Transactions { get; set; } = new List<FinancialTransaction>(); //الحركات المالية
    public ICollection<Debt> Debts { get; set; } = new List<Debt>(); //الديون
}
