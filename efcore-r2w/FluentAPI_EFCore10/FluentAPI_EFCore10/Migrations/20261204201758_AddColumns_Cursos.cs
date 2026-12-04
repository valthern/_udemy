using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FluentAPI_EFCore10.Migrations
{
    /// <inheritdoc />
    public partial class AddColumns_Cursos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                schema: "Academico",
                table: "Cursos",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<decimal>(
                name: "Precio",
                schema: "Academico",
                table: "Cursos",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "Academico",
                table: "Cursos",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumeroInscripciones",
                schema: "Academico",
                table: "Cursos",
                type: "int",
                nullable: false,
                computedColumnSql: "(SELECT COUNT(*) FROM Academico.Inscripciones i WHERE i.CursoId = Id)",
                stored: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NumeroInscripciones",
                schema: "Academico",
                table: "Cursos");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                schema: "Academico",
                table: "Cursos");

            migrationBuilder.DropColumn(
                name: "Precio",
                schema: "Academico",
                table: "Cursos");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "Academico",
                table: "Cursos");
        }
    }
}
