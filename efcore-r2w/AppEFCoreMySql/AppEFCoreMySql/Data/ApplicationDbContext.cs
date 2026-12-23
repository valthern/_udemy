using AppEFCoreMySql.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppEFCoreMySql.Data;

public class ApplicationDbContext : DbContext
{
    private readonly DbContextOptions<ApplicationDbContext> options;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Libro> Libros { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Libro>(entity =>
            {
                entity.ToTable("Libros");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Titulo)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(e => e.Autor)
                    .HasMaxLength(100);

                entity.Property(e => e.AnnoPublicacion)
                    .HasColumnType("int");

                entity.Property(e => e.Precio)
                    .HasPrecision(10, 2);

                entity.Property(e => e.Disponible)
                    .HasDefaultValue(true);
            });
    }
}
