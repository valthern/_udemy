using FluentAPI_EFCore10.Models.Entities;
using FluentAPI_EFCore10.Models.ValueObjects;
using Microsoft.AspNetCore.Mvc.ViewFeatures.Buffers;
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
    public DbSet<ReporteInscripciones> ReporteInscripciones { get; set; }
    public DbSet<CursoDuracion> CursosPorDuracion { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.ToTable("Estudiantes", "Academico");

            entity.HasKey(e => e.Id);

            #region Nombre
            entity.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(100);

            // Índice simple (mejora las búsquedas por nombre)
            entity.HasIndex(e => e.Nombre)
            .HasDatabaseName("IX_Estudiantes_Nombre");
            #endregion

            #region Email
            entity.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(150);

            entity.ToTable(tb => tb.HasCheckConstraint("CK_Estudiantes_Email", "[Email] LIKE '%_@_%._%'"));

            // Esta validación no se puede realizar con DataAnnotations, por lo que se hace con Fluent API.
            entity.HasIndex(e => e.Email)
            .IsUnique()
            .HasDatabaseName("IX_Estudiantes_Email");
            #endregion

            entity.ToTable(tb => tb.HasCheckConstraint("CK_Estudiantes_SitioWeb", "[SitioWeb] LIKE 'http%'"));

            #region Telefono
            entity.Property(e => e.Telefono)
            .HasMaxLength(15)
            .IsUnicode(false)
            .HasColumnType("varchar(15)");

            // Si el teléfono lo manejáramos como dun dato entero, ésta validación tendría cabida
            //entity.ToTable(tb => tb.HasCheckConstraint("CK_Estudiantes_Telefono", "[Telefono] >= 0"));
            #endregion

            #region Edad
            // Código obsoleto:
            //entity.HasCheckConstraint("CK_Estudiantes_Edad", "[Edad] BETWEEN 18 AND 100");

            // Edad con rango permitido (usando restricción SQL)
            entity.ToTable(tb => tb.HasCheckConstraint("CK_Estudiantes_Edad", "[Edad] BETWEEN 18 AND 100"));
            #endregion

            // Propiedad "owned"
            entity.OwnsOne(e => e.Direccion, dir =>
            {
                dir.Property(d => d.Calle)
                .HasMaxLength(100)
                .HasColumnName("Calle")
                .IsRequired();
                dir.Property(d => d.Ciudad)
                .HasMaxLength(50)
                .HasColumnName("Ciudad")
                .IsRequired();
                dir.Property(d => d.Pais)
                .HasMaxLength(50)
                .HasColumnName("Pais")
                .IsRequired();
            });

            // Mapeo a JSON: toda la clase ContactoExtra va en una sola columna
            //entity.OwnsOne(e => e.ContactoExtra, json =>
            //{
            //    // Convierte el objeto en JSON
            //    json.ToJson();
            //});

            entity.Property(e => e.FechaRegistro)
            .HasDefaultValueSql("GETDATE()");

            // Índice compuesto (mejora las búsquedas por nombre y edad)
            entity.HasIndex(e => new { e.Nombre, e.Edad })
            .HasDatabaseName("IX_Estudiantes_Nombre_Edad");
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

            #region Precio
            entity.Property(c => c.Precio)
            .HasColumnType("decimal(10, 2)")
            .HasDefaultValue(0);

            entity.ToTable(tb => tb.HasCheckConstraint("CK_Cursos_Precio", "[Precio] >= 0"));
            #endregion

            entity.Property(c => c.FechaCreacion)
            .HasDefaultValueSql("GETDATE()");

            #region NumeroInscripciones
            //entity.Property(c => c.NumeroInscripciones)
            //.HasComputedColumnSql("(SELECT COUNT(*) FROM Academico.Inscripciones i WHERE i.CursoId = Id)", stored: true);

            entity.Ignore(c => c.NumeroInscripciones);
            #endregion

            // Token de concurrencia.
            entity.Property(c => c.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

            // Filtro global: SÓLO CURSOS ACTIVOS. De esta manera, al consultar la tabla Cursos,
            // se aplicará automáticamente el filtro para traer sólo los cursos activos.
            entity.HasQueryFilter(c => c.Activo == true);
            // Para invalidar en un momento dado el filtro global, se puede usar el método IgnoreQueryFilters() en la consulta. Ejemplo:
            // var cursos = await _context.Cursos.IgnoreQueryFilters().ToListAsync();

            entity.Property(c => c.RangoRecomendado)
            .HasConversion(
                // De object a string (para guardar en la BD)
                value => value.ToString(),
                // De string a object (para leer el valor obtenido en la BD)
                value => RangoEdad.Parse(value))
            .HasMaxLength(20)
            .HasColumnName("RangoEdad")
            .IsUnicode(false);
        });

        modelBuilder.Entity<PerfilAcademico>(entity =>
        {
            entity.ToTable("PerfilesAcademicos", "Academico");

            entity.HasKey(p => p.Id);

            entity.Property(p => p.Nivel)
            .IsRequired()
            .HasMaxLength(150)
            .HasConversion<string>();

            entity.Property(p => p.Promedio)
            .HasPrecision(5, 2);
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

            entity.Property(c => c.Titulo)
            .IsRequired()
            .HasMaxLength(100);

            entity.Property(c => c.Contenido)
            .HasMaxLength(1000);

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

        // Llamar a la siembra de datos
        SeedData(modelBuilder);

        // Mapeo de la Vista SQL vw_ReporteInscripciones
        modelBuilder.Entity<ReporteInscripciones>(entity =>
        {
            // Sumamente necesario
            entity.HasNoKey();
            // nombre de la Vista
            entity.ToView("vw_ReporteInscripciones");
        });

        // Mapeo del SP SQL sp_ObtenerCursosConInscritos
        modelBuilder.Entity<ReporteInscripciones>(entity =>
        {
            entity.HasNoKey();
            // Nombre del Stored Procedure
            entity.ToSqlQuery("sp_ObtenerCursosConInscritos");
        });

        // Mapeo del SP SQL sp_ObtenerCursosPorDuracion
        modelBuilder.Entity<CursoDuracion>(entity =>
        {
            entity.HasNoKey();
            // A pesar que se trata de un SP, se utiliza ToView() con el parámetro en 'null' para mapear el resultado,
            // y después se llama al SP con FromSqlInterpolated() en el controlador para pasar los parámetros.
            entity.ToView(null);
        });
    }

    // Siembra de datos (Data Seeding)
    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Estudiante>().HasData(
            new Estudiante
            {
                Id = 1,
                Nombre = "Juan Pérez",
                Email = "juan.perez@mail.com",
                FechaRegistro = new DateTime(2024, 1, 15),
                Edad = 25,
                Telefono = "+573001112233",
                SitioWeb = "https://juanperez.dev",
                //ContactoExtra = new ContactoExtra
                //{
                //    LinkedIn = "https://linkedin.com/in/juanperez",
                //    Habilidades = new List<string> { "C#", "EF Core", "API REST" },
                //    Preferencias = new Preferencias { RecibirEmails = true, TemaOscuro = "Sí" }
                //}
            },
            new Estudiante
            {
                Id = 2,
                Nombre = "Ana Gómez",
                Email = "ana.gomez@mail.com",
                FechaRegistro = new DateTime(2024, 2, 10),
                Edad = 22,
                Telefono = "+573012223344",
                SitioWeb = "https://anagomez.com"
            },
            new Estudiante
            {
                Id = 3,
                Nombre = "Carlos Ruiz",
                Email = "carlos.ruiz@mail.com",
                FechaRegistro = new DateTime(2024, 3, 5),
                Edad = 30,
                Telefono = "+573023334455",
                SitioWeb = "https://carlosruiz.net"
            },
            new Estudiante
            {
                Id = 4,
                Nombre = "Laura Torres",
                Email = "laura.torres@mail.com",
                FechaRegistro = new DateTime(2024, 4, 12),
                Edad = 27,
                Telefono = "+573034445566",
                SitioWeb = "https://lauratorres.com"
            },
            new Estudiante
            {
                Id = 5,
                Nombre = "Andrés Martínez",
                Email = "andres.martinez@mail.com",
                FechaRegistro = new DateTime(2024, 5, 1),
                Edad = 29,
                Telefono = "+573045556677",
                SitioWeb = "https://andresmartinez.dev"
            }
        );

        modelBuilder.Entity<Curso>().HasData(
            new Curso
            {
                Id = 1,
                Titulo = "C# desde Cero",
                Descripcion = "Curso completo para aprender los fundamentos de C# y programación orientada a objetos.",
                DuracionHoras = 40,
                Precio = 99.99m,
                FechaCreacion = new DateTime(2024, 1, 1),
                NumeroInscripciones = 0,
                Activo = true
            },
            new Curso
            {
                Id = 2,
                Titulo = "ASP.NET MVC Avanzado",
                Descripcion = "Desarrollo web profesional con ASP.NET MVC, Razor y Entity Framework.",
                DuracionHoras = 50,
                Precio = 129.99m,
                FechaCreacion = new DateTime(2024, 2, 10),
                NumeroInscripciones = 0,
                Activo = true
            },
            new Curso
            {
                Id = 3,
                Titulo = "Entity Framework Core Completo",
                Descripcion = "Aprende a trabajar con bases de datos relacionales usando EF Core desde cero hasta avanzado.",
                DuracionHoras = 35,
                Precio = 149.99m,
                FechaCreacion = new DateTime(2024, 3, 15),
                NumeroInscripciones = 0,
                Activo = true
            },
            new Curso
            {
                Id = 4,
                Titulo = "Blazor WebAssembly Moderno",
                Descripcion = "Crea aplicaciones web interactivas en .NET usando Blazor y componentes reutilizables.",
                DuracionHoras = 45,
                Precio = 179.99m,
                FechaCreacion = new DateTime(2024, 4, 20),
                NumeroInscripciones = 0,
                Activo = true
            },
            new Curso
            {
                Id = 5,
                Titulo = "Clean Architecture en .NET",
                Descripcion = "Implementa una arquitectura profesional y escalable con principios SOLID, CQRS y DDD.",
                DuracionHoras = 60,
                Precio = 199.99m,
                FechaCreacion = new DateTime(2024, 5, 10),
                NumeroInscripciones = 0,
                Activo = true
            }
        );

        modelBuilder.Entity<Inscripcion>().HasData(
            new Inscripcion
            {
                EstudianteId = 1,
                CursoId = 1,
                FechaInscripcion = new DateTime(2024, 6, 1),
                Estado = "Activo",
                Calificacion = 4.5m
            },
            new Inscripcion
            {
                EstudianteId = 1,
                CursoId = 2,
                FechaInscripcion = new DateTime(2024, 6, 5),
                Estado = "Finalizado",
                Calificacion = 4.8m
            },
            new Inscripcion
            {
                EstudianteId = 2,
                CursoId = 3,
                FechaInscripcion = new DateTime(2024, 6, 10),
                Estado = "Activo",
                Calificacion = 4.9m
            },
            new Inscripcion
            {
                EstudianteId = 3,
                CursoId = 1,
                FechaInscripcion = new DateTime(2024, 6, 15),
                Estado = "Activo",
                Calificacion = 4.3m
            },
            new Inscripcion
            {
                EstudianteId = 4,
                CursoId = 4,
                FechaInscripcion = new DateTime(2024, 6, 20),
                Estado = "Activo",
                Calificacion = 4.6m
            },
            new Inscripcion
            {
                EstudianteId = 5,
                CursoId = 5,
                FechaInscripcion = new DateTime(2024, 6, 25),
                Estado = "Activo",
                Calificacion = 4.9m
            }
        );

        modelBuilder.Entity<Clase>().HasData(
            new Clase { Id = 1, Titulo = "Introducción a C#", Contenido = "Conceptos básicos del lenguaje C# y su entorno.", CursoId = 1 },
            new Clase { Id = 2, Titulo = "POO en C#", Contenido = "Principios de la Programación Orientada a Objetos.", CursoId = 1 },

            new Clase { Id = 3, Titulo = "Estructura MVC", Contenido = "Fundamentos de la arquitectura MVC en ASP.NET.", CursoId = 2 },
            new Clase { Id = 4, Titulo = "Controladores y Vistas", Contenido = "Creación y manejo de controladores y vistas Razor.", CursoId = 2 },

            new Clase { Id = 5, Titulo = "DbContext y entidades", Contenido = "Configuración inicial de Entity Framework Core.", CursoId = 3 },
            new Clase { Id = 6, Titulo = "Consultas LINQ", Contenido = "Uso de LINQ para acceder y filtrar datos.", CursoId = 3 },

            new Clase { Id = 7, Titulo = "Fundamentos de Blazor", Contenido = "Introducción a componentes y ciclo de vida.", CursoId = 4 },
            new Clase { Id = 8, Titulo = "Formularios y binding", Contenido = "Manejo de formularios en Blazor WebAssembly.", CursoId = 4 },

            new Clase { Id = 9, Titulo = "Principios SOLID", Contenido = "Aplicación práctica de los principios SOLID en .NET.", CursoId = 5 },
            new Clase { Id = 10, Titulo = "CQRS y MediatR", Contenido = "Implementación de CQRS usando MediatR.", CursoId = 5 }
        );

        modelBuilder.Entity<PerfilAcademico>().HasData(
            new PerfilAcademico
            {
                Id = 1,
                Nivel = "Licenciatura en Ingeniería de Software",
                Promedio = 4.5m,
                EstudianteId = 1
            },
            new PerfilAcademico
            {
                Id = 2,
                Nivel = "Maestría en Ciencia de Datos",
                Promedio = 4.8m,
                EstudianteId = 2
            },
            new PerfilAcademico
            {
                Id = 3,
                Nivel = "Licenciatura en Sistemas de Información",
                Promedio = 4.3m,
                EstudianteId = 3
            },
            new PerfilAcademico
            {
                Id = 4,
                Nivel = "Maestría en Inteligencia Artificial",
                Promedio = 4.9m,
                EstudianteId = 4
            },
            new PerfilAcademico
            {
                Id = 5,
                Nivel = "Licenciatura en Ciencias de la Computación",
                Promedio = 4.7m,
                EstudianteId = 5
            }
        );
    }
}
