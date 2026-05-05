namespace AlAlamiaCars.Data.Enums;

public enum CarStatus
{
    Unsold = 0, // لم تباع
    Sold = 1, // مباعة
    NotFullyPaidCash = 2, // لم تسدد بالكامل نقدا
    NotFullyPaidInstallment = 3, // لم تسدد بالكامل اقساط
    Returned = 4, // مسترجعة
    Reserved = 5 // محجوزة
}
    