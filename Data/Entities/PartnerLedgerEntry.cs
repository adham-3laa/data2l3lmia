using AlAlamiaCars.Data.Enums;

namespace AlAlamiaCars.Data.Entities;

// هذا الكيان يمثل قيد دفتر لأي شريك أو حساب شراكة داخل النظام مع تحديد صاحب القيد صراحة.
public class PartnerLedgerEntry : AuditableSoftDeletableEntity
{
    // المعرف الأساسي للقيد.
    public int LedgerEntryId { get; set; }
    // نوع مالك القيد حتى نعرف لأي جدول يتبع هذا السجل.
    public PartnerLedgerEntryOwnerType OwnerType { get; set; }
    // مرجع شريك السيارات إذا كان القيد يخصه.
    public int? CarPartnerId { get; set; }
    // مرجع حساب المعرض إذا كان القيد يخص الحساب نفسه.
    public int? ShowroomAccountId { get; set; }
    // مرجع شريك حساب المعرض إذا كان القيد يخص أحد شركاء المعرض.
    public int? ShowroomAccountPartnerId { get; set; }
    // مرجع شريك الأقساط إذا كان القيد يخص عمليات الأقساط.
    public int? InstallmentPartnerId { get; set; }
    // تاريخ القيد.
    public DateTime EntryDate { get; set; }
    // نوع القيد المالي أو التشغيلي.
    public PartnerLedgerEntryType Type { get; set; }
    // مبلغ القيد.
    public decimal Amount { get; set; }
    // اتجاه القيد: زيادة أو نقص أو محايد.
    public LedgerEntryDirection Direction { get; set; }
    // اسم المستخدم أو الجهة التي أنشأت القيد.
    public string? CreatedBy { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    // NOTE: detailed bank-account ownership between showroom account and showroom partners
    // is still pending final clarification from the client.
    public int? FinancialAccountId { get; set; }
    // مفتاح اختياري لمنع تكرار نفس القيد أكثر من مرة.
    public string? IdempotencyKey { get; set; }
    // نوع المرجع التشغيلي المرتبط بهذا القيد.
    public FinancialReferenceType? ReferenceType { get; set; }
    // معرف المرجع النصي في الكيان المرتبط.
    public string? ReferenceId { get; set; }
    // ملاحظات إضافية على القيد.
    public string? Notes { get; set; }

    // التنقل إلى شريك السيارات إن كان القيد يخصه.
    public CarPartner? CarPartner { get; set; }
    // التنقل إلى حساب المعرض إن كان القيد يخص الحساب نفسه.
    public ShowroomAccount? ShowroomAccount { get; set; }
    // التنقل إلى شريك حساب المعرض إن كان القيد يخصه.
    public ShowroomAccountPartner? ShowroomAccountPartner { get; set; }
    // التنقل إلى شريك الأقساط إن كان القيد يخصه.
    public InstallmentPartner? InstallmentPartner { get; set; }
    public FinancialAccount? FinancialAccount { get; set; }
}
