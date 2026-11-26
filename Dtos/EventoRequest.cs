using System.ComponentModel.DataAnnotations;

namespace TicketSale.Dtos;

// Se usa tanto para crear como para actualizar un evento.
public class EventoRequest
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres")]
    public string Nombre { get; set; } = "";

    [StringLength(500, ErrorMessage = "La descripción no puede pasar de 500 caracteres")]
    public string Descripcion { get; set; } = "";

    [Required(ErrorMessage = "El lugar es obligatorio")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "El lugar debe tener entre 2 y 100 caracteres")]
    public string Lugar { get; set; } = "";

    [Required(ErrorMessage = "La fecha es obligatoria")]
    public string? Fecha { get; set; }

    [Required(ErrorMessage = "La categoría es obligatoria")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "La categoría debe tener entre 2 y 50 caracteres")]
    public string Categoria { get; set; } = "";
}
