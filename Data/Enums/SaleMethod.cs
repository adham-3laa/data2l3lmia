namespace AlAlamiaCars.Data.Enums;

// طريقة إتمام عملية البيع على مستوى الصفقة نفسها.
public enum SaleMethod
{
    // البيع تم نقدًا بالكامل.
    Cash = 0,
    // البيع تم مع بقاء جزء مؤجل يسدد لاحقًا كدين.
    Deferred = 1,
    // البيع تم على أقساط.
    Installment = 2,
    // البيع تم بجزء مؤجل وجزء أقساط معًا.
    Mixed = 3
}
