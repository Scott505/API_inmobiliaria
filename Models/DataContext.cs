using Microsoft.EntityFrameworkCore;

namespace ApiNet.Models;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }

    public DbSet<Propietario> Propietarios { get; set; }
    public DbSet<Inquilino> Inquilinos { get; set; }
    public DbSet<Inmueble> Inmuebles { get; set; }
    public DbSet<Pago> Pagos { get; set; }
    public DbSet<Contrato> Contratos { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Relación Inmueble -> Propietario
        modelBuilder.Entity<Inmueble>()
            .HasOne(i => i.Duenio)
            .WithMany()
            .HasForeignKey(i => i.IdPropietario);

        // Relación Contrato -> Inquilino e Inmueble
        modelBuilder.Entity<Contrato>()
            .HasOne(c => c.Inquilino)
            .WithMany()
            .HasForeignKey(c => c.IdInquilino);

        modelBuilder.Entity<Contrato>()
            .HasOne(c => c.Inmueble)
            .WithMany()
            .HasForeignKey(c => c.IdInmueble);
    }
}