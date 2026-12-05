using Microsoft.EntityFrameworkCore;
using SistemaAgenciaTurismo.Models;
namespace SistemaAgenciaTurismo.Data;
public class SistemaAgenciaTurismoContext(DbContextOptions<SistemaAgenciaTurismoContext> options):DbContext(options) {
 public DbSet<Cliente> Clientes => Set<Cliente>();
 public DbSet<PaisDestino> PaisesDestino => Set<PaisDestino>();
 public DbSet<CidadeDestino> CidadesDestino => Set<CidadeDestino>();
 public DbSet<PacoteTuristico> PacotesTuristicos => Set<PacoteTuristico>();
 public DbSet<Reserva> Reservas => Set<Reserva>();
 protected override void OnModelCreating(ModelBuilder b) {
  base.OnModelCreating(b);
  b.Entity<CidadeDestino>().HasOne(c=>c.PaisDestino).WithMany(p=>p.Cidades).HasForeignKey(c=>c.PaisDestinoId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<PacoteTuristico>().HasMany(p=>p.Destinos).WithMany(c=>c.Pacotes).UsingEntity("PacoteCidadeDestino");
  b.Entity<Reserva>().HasOne(r=>r.Cliente).WithMany(c=>c.Reservas).HasForeignKey(r=>r.ClienteId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<Reserva>().HasOne(r=>r.PacoteTuristico).WithMany(p=>p.Reservas).HasForeignKey(r=>r.PacoteTuristicoId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<Reserva>().HasIndex(r=>new {r.ClienteId,r.PacoteTuristicoId}).IsUnique();
  b.Entity<PacoteTuristico>().Property(p=>p.Preco).HasPrecision(18,2);
 }
}