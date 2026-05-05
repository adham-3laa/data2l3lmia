using System.ComponentModel.DataAnnotations;

namespace AlAlamiaCars.Data.Entities;

/// <summary>
/// سجل دفعة فردية لمدين
/// </summary>
public class DebtorPayment : EntityBase
{
    public int DebtorId { get; set; }
    public Debtor? Debtor { get; set; }

    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }
}
