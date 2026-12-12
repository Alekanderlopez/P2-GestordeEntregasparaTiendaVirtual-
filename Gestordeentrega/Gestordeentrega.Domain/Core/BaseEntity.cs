namespace Gestordeentrega.Domain.Core;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    protected BaseEntity() { }

    protected BaseEntity(int id)
    {
        Id = id;
    }

    // Método abstracto: cada entidad define cómo se describe a sí misma.
    public abstract string Describe();
}