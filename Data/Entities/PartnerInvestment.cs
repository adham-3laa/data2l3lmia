using AlAlamiaCars.Data.Enums;

namespace AlAlamiaCars.Data.Entities;

// هذا الكيان يمثل دخول شريك سيارات في سيارة محددة بنسبة ومبلغ معلومين.
public class PartnerInvestment : AuditableSoftDeletableEntity
{
    // المعرف الأساسي لسجل الاستثمار.
    public int InvestmentId { get; set; }
    // مرجع شريك السيارات صاحب الاستثمار.
    public int CarPartnerId { get; set; }
    // مرجع السيارة التي دخل فيها الشريك.
    public int CarId { get; set; }
    // المبلغ الذي دخل به الشريك في سعر السيارة الرسمي.
    public decimal InvestedAmount { get; set; }
    // نسبة ملكية الشريك في هذه السيارة.
    public decimal SharePercent { get; set; }
    // حالة الاستثمار هل ما زال قائمًا أم تمت تصفيته.
    public PartnerInvestmentStatus Status { get; set; }

    // التنقل إلى بيانات شريك السيارات.
    public CarPartner? CarPartner { get; set; }
    // التنقل إلى بيانات السيارة.
    public Car? Car { get; set; }
}
