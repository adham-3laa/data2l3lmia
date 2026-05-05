namespace AlAlamiaCars.Data.Enums;

// أنواع قيود دفتر الشريك أو الحساب الشريكي.
public enum PartnerLedgerEntryType //نوع قيد دفتر الشريك
{
    // إيداع رأس مال أو دعم نقدي.
    Deposit = 0,
    // سحب من الرصيد أو رأس المال.
    Withdraw = 1,
    // دخول في استثمار.
    Invest = 2,
    // تصفية استثمار أو خروج منه.
    Divest = 3,
    // ربح محقق.
    Profit = 4,
    // خسارة محققة.
    Loss = 5,
    // إنشاء دين جديد.
    DebtCreate = 6,
    // سداد دين.
    DebtPay = 7,
    // استرداد دين ويأخذ نفس قيمة السداد لاعتباره نفس الاتجاه المحاسبي في النظام.
    DebtRepayment = DebtPay,
    // تسوية عامة.
    Adjustment = 8,
    // مصروفات معرض.
    ShowroomExpense = 9,
    // دخل عمولة.
    CommissionIncome = 11,
    // سحب أرباح.
    ProfitWithdraw = 12,
    // إثبات أو ترحيل الربح على الرصيد.
    ProfitRecognition = 15,
    // توزيع أصل الدين.
    PrincipalDistribution = 16,
    // توزيع الفوائد.
    InterestDistribution = 17,
    // إنشاء مستحق له.
    ReceivableCreated = 18,
    // تخفيض مستحق سابق.
    ReceivableReduced = 19,
    // استرداد مصروفات.
    ExpenseRecovery = 20,
    // اقتراض المعرض من الخزينة أو من جهة ممولة داخلية.
    ShowroomBorrowedFromTreasury = 21,
    // سداد قرض الخزينة.
    TreasuryLoanRepayment = 22,
    // تحميل مصروف شهري.
    MonthlyExpense = 23,
    // عكس استرداد بيع.
    SaleReturnReversal = 24,
    // سلفة راتب.
    SalaryAdvance = 25,
    // دخل مخالفة.
    ViolationIncome = 26,
    // سحب قيمة مخالفة.
    ViolationWithdraw = 27,
    // استرداد سلفة.
    AdvanceRepayment = 28,
    ProfitDistribution = 29,
    LossDistribution = 30,
    TemporaryDepositReceived = 31,
    TemporaryDepositApplied = 32,
    TemporaryDepositRefunded = 33,
    TemporaryViolationReceived = 34,
    TemporaryViolationReleased = 35
}
