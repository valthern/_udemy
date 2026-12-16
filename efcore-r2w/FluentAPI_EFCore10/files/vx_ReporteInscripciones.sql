USE FluentAPI_EFCore10db
GO

CREATE VIEW vw_ReporteInscripciones
AS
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
GROUP BY c.Id, c.Titulo
GO
