namespace FluentAPI_EFCore10.Models.Entities;

public class Estudiante
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Email { get; set; }
    public DateTime FechaRegistro { get; set; }
    public int Edad { get; set; }
    public string Telefono { get; set; }
    public string SitioWeb { get; set; }
    public PerfilAcademico PerfilAcademico { get; set; }
    // Propiedad de navegación para la relación muchos a muchos con Curso
    // (Para uso en configuración automática)
    //public List<Curso> Cursos { get; set; }
    public List<Inscripcion> Inscripciones { get; set; }
}
