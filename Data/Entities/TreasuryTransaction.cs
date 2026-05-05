using AlAlamiaCars.Data.Enums;

namespace AlAlamiaCars.Data.Entities;

public class TreasuryTransaction : AuditableSoftDeletableEntity
{
    public int TreasuryTransactionId { get; set; }
    public int TreasuryId { get; set; }
    public TreasuryOwnerType OwnerType { get; set; }
    public int? ShowroomAccountId { get; set; }
    public int? CarPartnerId { get; set; }
    public int? InstallmentPartnerId { get; set; }
    public DateTime EntryDate { get; set; }
    public decimal Amount { get; set; }
    public LedgerEntryDirection Direction { get; set; }
    public FinancialReferenceType? ReferenceType { get; set; }
    public string? ReferenceId { get; set; }
    public string? Notes { get; set; }

    public Treasury? Treasury { get; set; }
    public ShowroomAccount? ShowroomAccount { get; set; }
    public CarPartner? CarPartner { get; set; }
    public InstallmentPartner? InstallmentPartner { get; set; }
}
