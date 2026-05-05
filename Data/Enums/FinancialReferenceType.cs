namespace AlAlamiaCars.Data.Enums;

public enum FinancialReferenceType //نوع الحركة المالية
{
    Car = 1, // سيارة
    Sale = 2, // بيع
    CarPartner = 3, // شريك سيارات
    Installment = 4, // أقساط
    ShowroomExpense = 5, // مصروفات المعرض
    CarExpense = 6, // مصروفات السيارة
    Commission = 7, // عمولة
    ExpenseRecovery = 8, // استرداد مصروفات
    MonthlyExpense = 9, // مصروفات شهرية
    SaleReturn = 10, // استرداد بيع
    SalaryAdvance = 11, // سلفة راتب
    Violation = 12, // مخالفة
    AdvanceRepayment = 13, // استرداد سلفة
    Deposit = 14, // عربون
    DepositRefund = 15, // استرداد عربون
    ShowroomAccount = 16, // حساب المعرض
    ShowroomAccountPartner = 17, // شريك حساب المعرض
    InstallmentPartner = 18 // شريك أقساط
}
