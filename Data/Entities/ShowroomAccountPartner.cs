namespace AlAlamiaCars.Data.Entities;

// هذا الكيان يمثل أحد الشركاء الداخلين في حساب المعرض العام.
public sealed class ShowroomAccountPartner : AuditableSoftDeletableEntity
{
    // المعرف الأساسي لشريك حساب المعرض.
    public int ShowroomAccountPartnerId { get; set; }
    // مرجع حساب المعرض الذي ينتمي له هذا الشريك.
    public int ShowroomAccountId { get; set; }
    // اسم الشريك.
    public string Name { get; set; } = string.Empty;
    // هاتف الشريك.
    public string? Phone { get; set; }
    // رأس المال الدفتري لهذا الشريك داخل حساب المعرض.
    public decimal BookCapital { get; set; }
    // نسبة ملكية الشريك في حساب المعرض.
    public decimal OwnershipPercentage { get; set; }
    // هل الشريك ما زال نشطًا.
    public bool IsActive { get; set; } = true;
    // ملاحظات إضافية.
    public string? Notes { get; set; }

    // NOTE:
    // This entity currently represents ownership distribution for the showroom account.
    // Day-to-day operational movements are recorded on ShowroomAccount, then distributed
    // to partners when needed.
    // ShowroomAccountPartner does NOT have an independent cash balance in Treasury.
    // The cash of all showroom-account partners is aggregated in ShowroomAccount.CashBalance.
    // Detailed bank-account ownership between showroom account and its partners
    // is still pending final clarification from the client.

    // التنقل إلى حساب المعرض.
    public ShowroomAccount? ShowroomAccount { get; set; }
    // قيود دفتر هذا الشريك.
    public ICollection<PartnerLedgerEntry> LedgerEntries { get; set; } = new List<PartnerLedgerEntry>();
}
