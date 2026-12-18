using Microsoft.EntityFrameworkCore;
using ObraCircular.Models;

namespace ObraCircular.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Material> Materiais => Set<Material>();
    public DbSet<Anuncio> Anuncios => Set<Anuncio>();
    public DbSet<Negociacao> Negociacoes => Set<Negociacao>();
    public DbSet<Transportador> Transportadores => Set<Transportador>();
    public DbSet<Frete> Fretes => Set<Frete>();
    public DbSet<Entrega> Entregas => Set<Entrega>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Usuario>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Anuncio>().Property(x => x.Preco).HasPrecision(12, 2);
        modelBuilder.Entity<Frete>().Property(x => x.Valor).HasPrecision(12, 2);
        modelBuilder.Entity<Usuario>().HasMany(x => x.Anuncios).WithOne(x => x.Vendedor)
            .HasForeignKey(x => x.VendedorId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Anuncio>().HasOne(x => x.Material).WithMany()
            .HasForeignKey(x => x.MaterialId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Negociacao>().HasOne(x => x.Anuncio).WithMany()
            .HasForeignKey(x => x.AnuncioId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Frete>().HasOne(x => x.Anuncio).WithMany()
            .HasForeignKey(x => x.AnuncioId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Frete>().HasOne(x => x.Transportador).WithMany()
            .HasForeignKey(x => x.TransportadorId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Entrega>()
            .HasOne(x => x.Frete)
            .WithMany(x => x.Entregas)
            .HasForeignKey(x => x.FreteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
