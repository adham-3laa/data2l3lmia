using System.ComponentModel.DataAnnotations;

namespace AlAlamiaCars.Data.Entities;

/// <summary>
/// سجل دفعة فردية لدائن
/// </summary>
public class CreditorPayment : EntityBase
{
    public int CreditorId { get; set; }
    public Creditor? Creditor { get; set; }

    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }
}
