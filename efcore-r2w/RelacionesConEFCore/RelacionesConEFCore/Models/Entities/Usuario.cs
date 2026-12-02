using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RelacionesConEFCore.Models.Entities;

[Table("Usuarios", Schema = "blog")]
public class Usuario
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio."), MaxLength(100)]
    public required string Nombre { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio."), EmailAddress, MaxLength(150)]
    public required string Email { get; set; }

    public virtual PerfilUsuario Perfil { get; set; } = null;

    public virtual List<Comentario> Comentarios { get; set; }
}
