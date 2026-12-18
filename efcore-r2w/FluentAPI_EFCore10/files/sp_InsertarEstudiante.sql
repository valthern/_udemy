USE FluentAPI_EFCore10db
GO

CREATE or ALTER PROCEDURE sp_InsertarEstudiante
@Nombre AS nvarchar(100),
@Email AS nvarchar(100),
@Edad AS int,
@Telefono AS nvarchar(20),
@FechaRegistro AS datetime
AS
BEGIN
	INSERT INTO [Academico].[Estudiantes]
	(Nombre, Email, Edad, Telefono, FechaRegistro)
	VALUES
	(@Nombre, @Email, @Edad, @Telefono, @FechaRegistro)
END
GO
