using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FluentAPI_EFCore10.Migrations
{
    /// <inheritdoc />
    public partial class RelacionUnoAUno_PerfilesAcademicos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PerfilesAcademicos",
                schema: "Academico",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nivel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Promedio = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EstudianteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerfilesAcademicos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PerfilesAcademicos_Estudiantes_EstudianteId",
                        column: x => x.EstudianteId,
                        principalSchema: "Academico",
                        principalTable: "Estudiantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PerfilesAcademicos_EstudianteId",
                schema: "Academico",
                table: "PerfilesAcademicos",
                column: "EstudianteId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PerfilesAcademicos",
                schema: "Academico");
        }
    }
}
