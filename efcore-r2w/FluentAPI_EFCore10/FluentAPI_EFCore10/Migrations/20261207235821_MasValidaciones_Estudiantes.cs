using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FluentAPI_EFCore10.Migrations
{
    /// <inheritdoc />
    public partial class MasValidaciones_Estudiantes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Edad",
                schema: "Academico",
                table: "Estudiantes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SitioWeb",
                schema: "Academico",
                table: "Estudiantes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Telefono",
                schema: "Academico",
                table: "Estudiantes",
                type: "varchar(15)",
                unicode: false,
                maxLength: 15,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Estudiantes_Email",
                schema: "Academico",
                table: "Estudiantes",
                column: "Email",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Estudiantes_Edad",
                schema: "Academico",
                table: "Estudiantes",
                sql: "[Edad] BETWEEN 18 AND 100");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Estudiantes_Email",
                schema: "Academico",
                table: "Estudiantes",
                sql: "[Email] LIKE '%_@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Estudiantes_SitioWeb",
                schema: "Academico",
                table: "Estudiantes",
                sql: "[SitioWeb] LIKE 'http%'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Estudiantes_Telefono",
                schema: "Academico",
                table: "Estudiantes",
                sql: "[Telefono] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Estudiantes_Email",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Estudiantes_Edad",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Estudiantes_Email",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Estudiantes_SitioWeb",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Estudiantes_Telefono",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropColumn(
                name: "Edad",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropColumn(
                name: "SitioWeb",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropColumn(
                name: "Telefono",
                schema: "Academico",
                table: "Estudiantes");
        }
    }
}
