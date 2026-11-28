namespace CalculadoraRpn.API.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime FechaCreación { get; set; } = DateTime.UtcNow;
}