using FluentAPI_EFCore10.Models.ValueObjects;

namespace FluentAPI_EFCore10.Models.Entities;

public class Curso
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public int DuracionHoras { get; set; }
    public RangoEdad RangoRecomendado { get; set; }
    public decimal Precio { get; set; }
    public DateTime FechaCreacion { get; set; }
    public int NumeroInscripciones { get; set; }
    // Para control de concurrencia
    public byte[] RowVersion { get; set; }
    public bool Activo { get; set; } = true;
    public List<Clase> Clases { get; set; }
    // Propiedad de navegación para la relación muchos a muchos con Curso
    // (Para uso en configuración automática).
    //public List<Estudiante> Estudiantes { get; set; }
    public List<Inscripcion> Inscripciones { get; set; }
}
