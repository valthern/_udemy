namespace FluentAPI_EFCore10.Models.Entities;

public class PerfilAcademico
{
    public int Id { get; set; }
    public string Nivel { get; set; }
    public decimal Promedio { get; set; }
    public int EstudianteId { get; set; }
    public Estudiante Estudiante { get; set; }
}
