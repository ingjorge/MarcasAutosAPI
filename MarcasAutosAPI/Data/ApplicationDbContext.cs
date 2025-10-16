using Microsoft.EntityFrameworkCore;
using MarcasAutosAPI.Models;

namespace MarcasAutosAPI.Data
{
    /// <summary>
    /// Contexto de base de datos para la aplicación
    /// Maneja la conexión y operaciones con PostgreSQL
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// DbSet para la tabla MarcasAutos
        /// </summary>
        public DbSet<MarcaAuto> MarcasAutos { get; set; }

        /// <summary>
        /// Configuración del modelo y relaciones
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración adicional de la entidad MarcaAuto
            modelBuilder.Entity<MarcaAuto>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PaisOrigen).IsRequired().HasMaxLength(100);
                entity.Property(e => e.AnioFundacion).IsRequired();
                entity.HasIndex(e => e.Nombre).IsUnique();
            });
        }
    }
}