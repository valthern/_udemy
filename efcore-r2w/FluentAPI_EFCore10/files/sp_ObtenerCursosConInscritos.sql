USE FluentAPI_EFCore10db
GO

CREATE OR ALTER PROCEDURE sp_ObtenerCursosConInscritos
AS
BEGIN
	SET NOCOUNT ON

	SELECT
		c.Id CursoId,
		c.Titulo Curso,
		COUNT(i.CursoId) TotalInscritos,
		AVG(CAST(e.Edad AS float)) EdadPromedio
	FROM [Academico].[Cursos] c
	LEFT JOIN [Academico].[Inscripciones] i
	ON c.Id = i.CursoId
	LEFT JOIN [Academico].[Estudiantes] e
	ON i.EstudianteId = e.Id
	WHERE c.Activo = 1
	GROUP BY c.Id, c.Titulo
	ORDER BY TotalInscritos DESC

END
GO
