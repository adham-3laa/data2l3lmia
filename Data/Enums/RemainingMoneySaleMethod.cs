namespace AlAlamiaCars.Data.Enums;

// يحدد طريقة التعامل مع الجزء المتبقي من قيمة البيع إذا لم يُسدَّد كاملًا وقت البيع.
public enum RemainingMoneySaleMethod
{
   // الجزء المتبقي سيظل دينًا مؤجلًا يُسدد لاحقًا.
   Cash = 0,
   // الجزء المتبقي كله سيتحول إلى أقساط.
   Installment = 1,
   // جزء من المتبقي دين مؤجل وجزء آخر أقساط.
   Mixed = 2
}
