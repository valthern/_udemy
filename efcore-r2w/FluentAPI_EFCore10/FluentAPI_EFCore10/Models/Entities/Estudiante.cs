using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FluentAPI_EFCore10.Models.Entities;

public class Estudiante
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [MaxLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    public string Nombre { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [EmailAddress(ErrorMessage = "El campo {0} debe ser una dirección de correo válida.")]
    public string Email { get; set; }

    public DateTime FechaRegistro { get; set; }

    [Range(18, 100, ErrorMessage = "La edad debe estar entre 18 y 100.")]
    public int Edad { get; set; }

    [MaxLength(15, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
    [Phone(ErrorMessage = "El campo {0} debe ser un número de teléfono válido.")]
    public string Telefono { get; set; }

    [RegularExpression(@"^http[s]?:\/\/.*$", ErrorMessage = "El campo {0} debe ser una URL válida.")]
    public string SitioWeb { get; set; }

    public Direccion Direccion { get; set; }

    //public ContactoExtra ContactoExtra { get; set; }

    //public Preferencias Preferencias { get; set; }

    public PerfilAcademico PerfilAcademico { get; set; }

    // Propiedad de navegación para la relación muchos a muchos con Curso
    // (Para uso en configuración automática)
    //public List<Curso> Cursos { get; set; }

    public List<Inscripcion> Inscripciones { get; set; }
}

// Sólo informativo. lo definiremos con Fluent API.
[Owned]
public class Direccion
{
    public string Calle { get; set; }
    public string Ciudad { get; set; }
    public string Pais { get; set; }
}

//[Owned]
//public class ContactoExtra
//{
//    public string LinkedIn { get; set; }
//    public List<string> Habilidades { get; set; }
//    public Preferencias Preferencias { get; set; }
//}

//[Owned]
//public class Preferencias
//{
//    public bool RecibirEmails { get; set; }
//    public string TemaObscuro { get; set; }
//}