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
    public DbSet<Inscripcion> Inscripciones { get; set; }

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

            #region Email
            entity.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(150);

            entity.ToTable(tb => tb.HasCheckConstraint("CK_Estudiantes_Email", "[Email] LIKE '%_@_%._%'"));

            // Esta validación no se puede realizar con DataAnnotations, por lo que se hace con Fluent API.
            entity.HasIndex(e => e.Email)
            .IsUnique();
            #endregion

            entity.ToTable(tb => tb.HasCheckConstraint("CK_Estudiantes_SitioWeb", "[SitioWeb] LIKE 'http%'"));

            #region Telefono
            entity.Property(e => e.Telefono)
            .HasMaxLength(15)
            .IsUnicode(false);

            entity.ToTable(tb => tb.HasCheckConstraint("CK_Estudiantes_Telefono", "[Telefono] >= 0"));
            #endregion

            #region Edad
            // Código obsoleto:
            //entity.HasCheckConstraint("CK_Estudiantes_Edad", "[Edad] BETWEEN 18 AND 100");

            // Edad con rango permitido (usando restricción SQL)
            entity.ToTable(tb => tb.HasCheckConstraint("CK_Estudiantes_Edad", "[Edad] BETWEEN 18 AND 100"));
            #endregion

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

            entity.Property(c => c.Precio)
            .HasColumnType("decimal(10, 2)")
            .HasDefaultValue(0);

            entity.Property(c => c.FechaCreacion)
            .HasDefaultValueSql("GETDATE()");

            //entity.Property(c => c.NumeroInscripciones)
            //.HasComputedColumnSql("(SELECT COUNT(*) FROM Academico.Inscripciones i WHERE i.CursoId = Id)", stored: true);

            entity.Ignore(c => c.NumeroInscripciones);

            // Token de concurrencia.
            entity.Property(c=> c.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();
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

        modelBuilder.Entity<Clase>(entity =>
        {
            entity.ToTable("Clases", "Academico");

            entity.HasKey(c => c.Id);

            entity.HasOne(c => c.Curso)
            .WithMany(curso => curso.Clases)
            .HasForeignKey(c => c.CursoId)
            .OnDelete(DeleteBehavior.Cascade);
        });

        // Configuración de la relación muchos a muchos entre Estudiante y Curso
        // (Forma automática)
        //modelBuilder.Entity<Estudiante>()
        //    .HasMany(e=>e.Cursos)
        //    .WithMany(c=>c.Estudiantes)
        //    .UsingEntity(j=>j.ToTable("Inscripciones", "Academico"));

        // Configuración de la relación muchos a muchos entre Estudiante y Curso
        // (Forma manual)
        modelBuilder.Entity<Inscripcion>(entity =>
        {
            entity.ToTable("Inscripciones", "Academico");

            entity.HasKey(i => new { i.EstudianteId, i.CursoId });

            entity.HasOne(i => i.Estudiante)
            .WithMany(e => e.Inscripciones)
            .HasForeignKey(i => i.EstudianteId)
            .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(i => i.Curso)
            .WithMany(c => c.Inscripciones)
            .HasForeignKey(i => i.CursoId)
            .OnDelete(DeleteBehavior.Cascade);

            entity.Property(i => i.FechaInscripcion)
            .HasDefaultValueSql("GETDATE()");

            entity.Property(i => i.Estado)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue("Activo");

            entity.Property(i => i.Calificacion)
            .HasPrecision(5, 2);
        });
    }
}
