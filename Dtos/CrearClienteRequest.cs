using System.ComponentModel.DataAnnotations;

namespace TicketSale.Dtos;

public class CrearClienteRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "El correo no es válido")]
    [StringLength(256, ErrorMessage = "El correo no puede pasar de 256 caracteres")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [StringLength(72, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre 6 y 72 caracteres")]
    public string Password { get; set; } = "";
}
