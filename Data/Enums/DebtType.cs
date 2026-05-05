namespace AlAlamiaCars.Data.Enums;

// يحدد نوع الدين أو المستحق داخل النظام.
public enum DebtType
{
    // دين بيع آجل على عميل/مدين.
    SaleDeferredReceivable = 0,
    // مستحق أقساط على عميل ممول بواسطة شريك الأقساط.
    InstallmentReceivable = 1,
    // دين شراء أو التزام للمورد.
    PurchasePayable = 2,
    // دين أو التزام عام آخر.
    GeneralPayable = 3,
    // مستحق عام آخر.
    GeneralReceivable = 4
}
