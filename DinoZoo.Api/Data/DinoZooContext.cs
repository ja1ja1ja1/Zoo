using DinoZoo.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace DinoZoo.Api.Data
{
    public class DinoZooContext : DbContext
    {
        public DbSet<Dinossauro> Dinossauros { get; set; }
        public DbSet<Zoo> Zoos { get; set; }
        public DbSet<RecintoZoo> RecintosZoo { get; set; }
        public DbSet<TipoRecinto> TiposRecintos { get; set; }
        public DbSet<Especie> Especies { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Dinossauro>().Property(d => d.Nome).HasMaxLength(50);
            modelBuilder.Entity<Especie>().Property(e => e.Nome).HasMaxLength(50);
            modelBuilder.Entity<Zoo>().Property(z => z.Nome).HasMaxLength(50);
            modelBuilder.Entity<TipoRecinto>().Property(t => t.Nome).HasMaxLength(50);

            modelBuilder.Entity<Dinossauro>()
                .HasOne(d => d.RecintoZoo)
                .WithMany(r => r.Dinossauros)
                .HasForeignKey(d => new { d.RecintoZooId, d.ZooId })
                .HasPrincipalKey(r => new { r.Id, r.ZooId })
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Dinossauro>()
                .HasOne(d => d.Especie)
                .WithMany(e => e.Dinossauros)
                .HasForeignKey(d => d.EspecieId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Dinossauro>()
                .HasOne(d => d.Zoo)
                .WithMany(z => z.Dinossauros)
                .HasForeignKey(d => d.ZooId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<RecintoZoo>()
                .HasOne(r => r.Zoo)
                .WithMany(z => z.Recintos)
                .HasForeignKey(d => d.ZooId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<RecintoZoo>()
                .HasOne(r => r.TipoRecinto)
                .WithMany(t => t.Recintos)
                .HasForeignKey(r => r.TipoRecintoId)
                .OnDelete(DeleteBehavior.NoAction);
        }

        public DinoZooContext(DbContextOptions<DinoZooContext> options) : base(options)
        {

        }

    }
}
