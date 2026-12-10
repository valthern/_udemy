using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FluentAPI_EFCore10.Migrations
{
    /// <inheritdoc />
    public partial class SeedInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Estudiantes_Telefono",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.AlterColumn<decimal>(
                name: "Promedio",
                schema: "Academico",
                table: "PerfilesAcademicos",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<string>(
                name: "Calle",
                schema: "Academico",
                table: "Estudiantes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ciudad",
                schema: "Academico",
                table: "Estudiantes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Pais",
                schema: "Academico",
                table: "Estudiantes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                schema: "Academico",
                table: "Cursos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                schema: "Academico",
                table: "Cursos",
                columns: new[] { "Id", "Activo", "Descripcion", "DuracionHoras", "FechaCreacion", "Precio", "Titulo" },
                values: new object[,]
                {
                    { 1, true, "Curso completo para aprender los fundamentos de C# y programación orientada a objetos.", 40, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 99.99m, "C# desde Cero" },
                    { 2, true, "Desarrollo web profesional con ASP.NET MVC, Razor y Entity Framework.", 50, new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 129.99m, "ASP.NET MVC Avanzado" },
                    { 3, true, "Aprende a trabajar con bases de datos relacionales usando EF Core desde cero hasta avanzado.", 35, new DateTime(2024, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 149.99m, "Entity Framework Core Completo" },
                    { 4, true, "Crea aplicaciones web interactivas en .NET usando Blazor y componentes reutilizables.", 45, new DateTime(2024, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 179.99m, "Blazor WebAssembly Moderno" },
                    { 5, true, "Implementa una arquitectura profesional y escalable con principios SOLID, CQRS y DDD.", 60, new DateTime(2024, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 199.99m, "Clean Architecture en .NET" }
                });

            migrationBuilder.InsertData(
                schema: "Academico",
                table: "Estudiantes",
                columns: new[] { "Id", "Edad", "Email", "FechaRegistro", "Nombre", "SitioWeb", "Telefono" },
                values: new object[,]
                {
                    { 1, 25, "juan.perez@mail.com", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Juan Pérez", "https://juanperez.dev", "+573001112233" },
                    { 2, 22, "ana.gomez@mail.com", new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana Gómez", "https://anagomez.com", "+573012223344" },
                    { 3, 30, "carlos.ruiz@mail.com", new DateTime(2024, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Carlos Ruiz", "https://carlosruiz.net", "+573023334455" },
                    { 4, 27, "laura.torres@mail.com", new DateTime(2024, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Laura Torres", "https://lauratorres.com", "+573034445566" },
                    { 5, 29, "andres.martinez@mail.com", new DateTime(2024, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Andrés Martínez", "https://andresmartinez.dev", "+573045556677" }
                });

            migrationBuilder.InsertData(
                schema: "Academico",
                table: "Clases",
                columns: new[] { "Id", "Contenido", "CursoId", "Titulo" },
                values: new object[,]
                {
                    { 1, "Conceptos básicos del lenguaje C# y su entorno.", 1, "Introducción a C#" },
                    { 2, "Principios de la Programación Orientada a Objetos.", 1, "POO en C#" },
                    { 3, "Fundamentos de la arquitectura MVC en ASP.NET.", 2, "Estructura MVC" },
                    { 4, "Creación y manejo de controladores y vistas Razor.", 2, "Controladores y Vistas" },
                    { 5, "Configuración inicial de Entity Framework Core.", 3, "DbContext y entidades" },
                    { 6, "Uso de LINQ para acceder y filtrar datos.", 3, "Consultas LINQ" },
                    { 7, "Introducción a componentes y ciclo de vida.", 4, "Fundamentos de Blazor" },
                    { 8, "Manejo de formularios en Blazor WebAssembly.", 4, "Formularios y binding" },
                    { 9, "Aplicación práctica de los principios SOLID en .NET.", 5, "Principios SOLID" },
                    { 10, "Implementación de CQRS usando MediatR.", 5, "CQRS y MediatR" }
                });

            migrationBuilder.InsertData(
                schema: "Academico",
                table: "Inscripciones",
                columns: new[] { "CursoId", "EstudianteId", "Calificacion", "Estado", "FechaInscripcion" },
                values: new object[,]
                {
                    { 1, 1, 4.5m, "Activo", new DateTime(2024, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 1, 4.8m, "Finalizado", new DateTime(2024, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 2, 4.9m, "Activo", new DateTime(2024, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1, 3, 4.3m, "Activo", new DateTime(2024, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 4, 4.6m, "Activo", new DateTime(2024, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 5, 4.9m, "Activo", new DateTime(2024, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                schema: "Academico",
                table: "PerfilesAcademicos",
                columns: new[] { "Id", "EstudianteId", "Nivel", "Promedio" },
                values: new object[,]
                {
                    { 1, 1, "Licenciatura en Ingeniería de Software", 4.5m },
                    { 2, 2, "Maestría en Ciencia de Datos", 4.8m },
                    { 3, 3, "Licenciatura en Sistemas de Información", 4.3m },
                    { 4, 4, "Maestría en Inteligencia Artificial", 4.9m },
                    { 5, 5, "Licenciatura en Ciencias de la Computación", 4.7m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Estudiantes_Nombre",
                schema: "Academico",
                table: "Estudiantes",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IX_Estudiantes_Nombre_Edad",
                schema: "Academico",
                table: "Estudiantes",
                columns: new[] { "Nombre", "Edad" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Cursos_Precio",
                schema: "Academico",
                table: "Cursos",
                sql: "[Precio] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Estudiantes_Nombre",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropIndex(
                name: "IX_Estudiantes_Nombre_Edad",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Cursos_Precio",
                schema: "Academico",
                table: "Cursos");

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Inscripciones",
                keyColumns: new[] { "CursoId", "EstudianteId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Inscripciones",
                keyColumns: new[] { "CursoId", "EstudianteId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Inscripciones",
                keyColumns: new[] { "CursoId", "EstudianteId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Inscripciones",
                keyColumns: new[] { "CursoId", "EstudianteId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Inscripciones",
                keyColumns: new[] { "CursoId", "EstudianteId" },
                keyValues: new object[] { 4, 4 });

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Inscripciones",
                keyColumns: new[] { "CursoId", "EstudianteId" },
                keyValues: new object[] { 5, 5 });

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "PerfilesAcademicos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "PerfilesAcademicos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "PerfilesAcademicos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "PerfilesAcademicos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "PerfilesAcademicos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Cursos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Cursos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Cursos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Cursos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Cursos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Estudiantes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Estudiantes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Estudiantes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Estudiantes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Estudiantes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "Calle",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropColumn(
                name: "Ciudad",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropColumn(
                name: "Pais",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropColumn(
                name: "Activo",
                schema: "Academico",
                table: "Cursos");

            migrationBuilder.AlterColumn<decimal>(
                name: "Promedio",
                schema: "Academico",
                table: "PerfilesAcademicos",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Estudiantes_Telefono",
                schema: "Academico",
                table: "Estudiantes",
                sql: "[Telefono] >= 0");
        }
    }
}
