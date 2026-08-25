namespace PrecinhoBOT.Business.Models;

public abstract class Entity
{
    public Guid Id { get; set; }
    public DateTime CriadoEm { get; set; }

    protected Entity()
    {
        Id = Guid.NewGuid();
        CriadoEm = DateTime.UtcNow;
    }
}
