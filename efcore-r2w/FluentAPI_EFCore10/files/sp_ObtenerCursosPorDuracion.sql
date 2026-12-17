USE FluentAPI_EFCore10db
GO

CREATE OR ALTER PROCEDURE sp_ObtenerCursosPorDuracion
    @MinimoHoras INT
AS
BEGIN
    SET NOCOUNT ON

    SELECT
        c.Id AS CursoId,
        c.Titulo AS Curso,
        c.DuracionHoras,
        COUNT(i.CursoId) AS TotalInscritos
    FROM Academico.Cursos c
    LEFT JOIN Academico.Inscripciones i
    ON c.Id = i.CursoId
    WHERE
        c.DuracionHoras >= @MinimoHoras AND
        c.Activo = 1
    GROUP BY c.Id, c.Titulo, c.DuracionHoras
    ORDER BY c.DuracionHoras DESC
END
GO
