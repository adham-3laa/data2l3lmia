namespace AlAlamiaCars.Data.Enums;

/// <summary>
/// حالة السداد للمديونين والدائنين
/// </summary>
public enum SettlementStatus
{
    Unpaid = 0,   // لم يُسدَّد
    Partial = 1,  // جزئي
    Paid = 2      // مسدد
}
