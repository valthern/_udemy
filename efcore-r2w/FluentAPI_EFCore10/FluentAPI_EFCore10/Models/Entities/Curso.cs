namespace FluentAPI_EFCore10.Models.Entities;

public class Curso
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public int DuracionHoras { get; set; }
    public List<Clase> Clases { get; set; }
}

