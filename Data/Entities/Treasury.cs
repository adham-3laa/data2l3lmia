namespace AlAlamiaCars.Data.Entities;

// الخزنة تحتوي الكاش الفعلي المجمع في السيستم:
// كاش حساب المعرض + كاش شركاء السيارات + كاش شركاء الأقساط.
// أما شركاء حساب المعرض فلا يملكون كاشًا مستقلًا داخل الخزنة،
// لأن كاشهم متجمع أصلًا داخل CashBalance الخاص بحساب المعرض.
public class Treasury : AuditableSoftDeletableEntity
{
    public int TreasuryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal CurrentBalance { get; set; }
    public string? Notes { get; set; }

    public ICollection<TreasuryTransaction> Transactions { get; set; } = new List<TreasuryTransaction>();
}
