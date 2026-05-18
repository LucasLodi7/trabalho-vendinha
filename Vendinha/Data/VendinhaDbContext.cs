using Microsoft.EntityFrameworkCore;
using Vendinha.Core.Models;
using Vendinha.Models;

namespace Vendinha.Data
{
    public class VendinhaDbContext : DbContext
    {
        public DbSet<Cliente> Clientes => Set<Cliente>();

        public DbSet<Divida> Dividas => Set<Divida>();

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(@"Data Source=C:\Users\LUCAS\Downloads\Vendinha\Vendinha\Vendinha\vendinha.db");
        }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            var modelCliente = modelBuilder.Entity<Cliente>();

            modelCliente.ToTable("clientes");

            modelCliente.HasKey(c => c.Id);

            modelCliente.HasIndex(c => c.CPF)
                .IsUnique();

            var modelDivida = modelBuilder.Entity<Divida>();

            modelDivida.ToTable("dividas");

            modelDivida.HasKey(d => d.Id);

            modelDivida.HasOne(d => d.Cliente)
                .WithMany(c => c.Dividas)
                .HasForeignKey(d => d.ClienteId);

            base.OnModelCreating(modelBuilder);
        }
    }
}