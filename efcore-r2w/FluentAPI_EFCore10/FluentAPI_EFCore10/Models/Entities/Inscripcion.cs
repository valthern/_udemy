namespace FluentAPI_EFCore10.Models.Entities;

public class Inscripcion
{
    public int EstudianteId { get; set; }
    public int CursoId { get; set; }
    public DateTime FechaInscripcion { get; set; }
    // Eemplo: "Activo", "Finalizado".
    public string Estado { get; set; }
    public decimal? Calificacion { get; set; }
    public Estudiante Estudiante { get; set; }
    public Curso Curso { get; set; }
}
