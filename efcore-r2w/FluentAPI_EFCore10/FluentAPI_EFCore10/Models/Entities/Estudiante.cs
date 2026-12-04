namespace FluentAPI_EFCore10.Models.Entities;

public class Estudiante
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Email { get; set; }
    public DateTime FechaRegistro { get; set; }
    public PerfilAcademico PerfilAcademico { get; set; }
    public List<Curso> Cursos { get; set; }
}

