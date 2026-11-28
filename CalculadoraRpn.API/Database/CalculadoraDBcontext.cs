using CalculadoraRpn.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalculadoraRpn.API.Database;

public class CalculadoraDbContext : DbContext
{
    public CalculadoraDbContext(DbContextOptions<CalculadoraDbContext> options)
        : base(options)
    {
    }

    public DbSet<OperacionEntity> Operaciones { get; set; }
    public DbSet<PasoEntity> Pasos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OperacionEntity>()
            .HasMany(o => o.Pasos)
            .WithOne(p => p.Operacion)
            .HasForeignKey(p => p.OperacionId)
            .OnDelete(DeleteBehavior.Cascade); 
    }
}

