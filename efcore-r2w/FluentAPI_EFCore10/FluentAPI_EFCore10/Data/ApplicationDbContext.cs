using FluentAPI_EFCore10.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FluentAPI_EFCore10.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Estudiante> Estudiantes { get; set; }
    public DbSet<Curso> Cursos { get; set; }
    public DbSet<PerfilAcademico> PerfilesAcademicos { get; set; }
    public DbSet<Clase> Clases { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.ToTable("Estudiantes", "Academico");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(100);

            entity.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(150);

            entity.Property(e => e.FechaRegistro)
            .HasDefaultValueSql("GETDATE()");
        });

        modelBuilder.Entity<Curso>(entity =>
        {
            entity.ToTable("Cursos", "Academico");

            entity.HasKey(e => e.Id);

            entity.Property(c => c.Titulo)
            .IsRequired()
            .HasMaxLength(120);

            entity.Property(c => c.Descripcion)
            .HasColumnType("text");

            entity.Property(c => c.DuracionHoras)
            .HasDefaultValue(1);
        });

        modelBuilder.Entity<PerfilAcademico>(entity =>
        {
            entity.ToTable("PerfilesAcademicos", "Academico");

            entity.HasKey(p => p.Id);

            //entity.Property(p => p.Nivel)
            //.IsRequired()
            //.HasMaxLength(50);

            //entity.Property(p => p.Promedio)
            //.HasColumnType("decimal(5, 2)");

            entity.HasOne(p => p.Estudiante)
            .WithOne(e => e.PerfilAcademico)
            .HasForeignKey<PerfilAcademico>(p => p.EstudianteId)
            .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Clase>(entity=>
        {
            entity.ToTable("Clases", "Academico");

            entity.HasKey(c => c.Id);

            entity.HasOne(c => c.Curso)
            .WithMany(curso => curso.Clases)
            .HasForeignKey(c => c.CursoId)
            .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
