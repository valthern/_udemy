namespace FluentAPI_EFCore10.Models.Entities;

public class ReporteInscripciones
{
    public int CursoId { get; set; }
    public string Curso { get; set; }
    public int TotalInscritos { get; set; }
    public double? EdadPromedio { get; set; }
}
