namespace AlAlamiaCars.Data.Enums;

// يحدد هل استثمار الشريك في السيارة ما زال قائمًا أم تم إغلاقه.
public enum PartnerInvestmentStatus
{
    // الاستثمار ما زال فعالًا.
    Active = 0,
    // الاستثمار تم إغلاقه أو تصفيته.
    Closed = 1
}
