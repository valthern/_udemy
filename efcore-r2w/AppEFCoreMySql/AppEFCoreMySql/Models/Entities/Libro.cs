using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AppEFCoreMySql.Models.Entities;

public class Libro
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio"), MaxLength(150, ErrorMessage = "El campo {0} debe tener máximo {1} caracteres")]
    public required string Titulo { get; set; }

    [MaxLength(100, ErrorMessage = "El campo {0} debe tener máximo {1} caracteres")]
    public string Autor { get; set; }

    [Range(1900, 2100, ErrorMessage = "El campo {0} debe estar entre {1} y {2}")]
    public int AnnoPublicacion { get; set; }

    [Precision(10,2)]
    public decimal Precio { get; set; }

    public bool Disponible { get; set; }
}
