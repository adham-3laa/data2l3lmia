namespace AlAlamiaCars.Data.Enums;

// يحدد اتجاه تأثير قيد الدفتر على الرصيد.
public enum LedgerEntryDirection
{
    // القيد لا يسبب زيادة أو نقصًا مباشرًا.
    Neutral = 0,
    // القيد يزيد الرصيد أو الحق.
    Increase = 1,
    // القيد ينقص الرصيد أو الحق.
    Decrease = -1
}
