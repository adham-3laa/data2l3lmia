namespace AlAlamiaCars.Data.Entities;

public class CarDue : EntityBase //الالتزامات المستحقة على السيارة
{
    public DateTime DueDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal? PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public int? CarId { get; set; }
    public string? Notes { get; set; }

    public Car? Car { get; set; }
}
