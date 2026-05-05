namespace AlAlamiaCars.Data.Entities;

public class CarColor : EntityBase
{
    public string Name { get; set; } = string.Empty;

    public ICollection<Car> Cars { get; set; } = new List<Car>();
}
