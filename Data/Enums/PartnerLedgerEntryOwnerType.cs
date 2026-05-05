namespace AlAlamiaCars.Data.Enums;

// يحدد نوع الجهة المالكة لقيد دفتر الشريك.
public enum PartnerLedgerEntryOwnerType
{
    // القيد يخص شريك سيارات.
    CarPartner = 1,
    // القيد يخص حساب المعرض نفسه.
    ShowroomAccount = 2,
    // القيد يخص شريكًا من شركاء حساب المعرض.
    ShowroomAccountPartner = 3,
    // القيد يخص شريك الأقساط.
    InstallmentPartner = 4
}
