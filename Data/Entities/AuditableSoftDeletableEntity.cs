namespace AlAlamiaCars.Data.Entities;

public abstract class AuditableSoftDeletableEntity : IEntityBase
{
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
