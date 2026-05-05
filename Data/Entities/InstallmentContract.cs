using AlAlamiaCars.Data.Enums;

namespace AlAlamiaCars.Data.Entities;

public class InstallmentContract : AuditableSoftDeletableEntity //عقد التقسيط
{
    public int ContractId { get; set; } //معرف العقد
    public int SaleId { get; set; } //معرف البيع
    public int CarId { get; set; } //معرف السيارة
    public int DebtorId { get; set; } //معرف المدين الذي سيتابع عليه العقد
    public int InstallmentPartnerId { get; set; } //معرف شريك الأقساط الممول
    public string? CustomerName { get; set; } //اسم العميل
    public string? Address { get; set; } //العنوان
    public string? Phone { get; set; } //رقم الهاتف
    public int MonthsCount { get; set; } //عدد الشهور
    public decimal InterestRatePercent { get; set; } //نسبة الفائدة
    public decimal DownPayment { get; set; } //الدفعة المقدمة
    public decimal ContractTotal { get; set; } //اجمالي العقد
    public decimal PaidTotal { get; set; } //المبلغ المدفوع
    public decimal RemainingTotal { get; set; } //المبلغ المتبقي
    public InstallmentContractStatus Status { get; set; } //حالة العقد

    public Sale? Sale { get; set; }
    public Car? Car { get; set; }
    public Debtor? Debtor { get; set; }
    public InstallmentPartner? InstallmentPartner { get; set; }
    public ICollection<InstallmentScheduleItem> InstallmentScheduleItems { get; set; } = new List<InstallmentScheduleItem>();
    public ICollection<InstallmentPayment> Payments { get; set; } = new List<InstallmentPayment>();
}
