using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RelacionesConEFCore.Models.Entities;

[Table("Articulos", Schema = "blog")]
public class Articulo
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public required string Titulo { get; set; }

    [Required]
    public required string Contenido { get; set; }

    // Convención: CategoriaId es FK hacia Categoria.Id
    //[ForeignKey(nameof(Categoria))] // Se refeiere a la navegación
    public int CategoriaId { get; set; }

    public virtual Categoria Categoria { get; set; }

    public virtual List<Etiqueta> Etiquetas { get; set; }

    public virtual List<Comentario> Comentarios { get; set; }

    // Nueva propiedad para control de concurrencia.
    [Timestamp]
    public byte[]? RowVersion { get; set; }
}
