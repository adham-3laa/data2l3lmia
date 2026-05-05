namespace AlAlamiaCars.Data.Entities;

public abstract class EntityBase : AuditableSoftDeletableEntity
{
    public int Id { get; set; }
}
