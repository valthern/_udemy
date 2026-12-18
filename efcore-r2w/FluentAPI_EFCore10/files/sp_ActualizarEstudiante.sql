USE FluentAPI_EFCore10db
GO

CREATE or ALTER PROCEDURE sp_ActualizarEstudiante
    @Id int,
    @Nombre nvarchar(100),
    @Email nvarchar(100),
    @Edad int,
    @Telefono nvarchar(20)
AS
BEGIN
    UPDATE [Academico].[Estudiantes]
    SET Nombre = @Nombre,
        Email = @Email,
        Edad = @Edad,
        Telefono = @Telefono
    WHERE Id = @Id
END
