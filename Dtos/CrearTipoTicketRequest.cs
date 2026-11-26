using System.ComponentModel.DataAnnotations;

namespace TicketSale.Dtos;

public class CrearTipoTicketRequest
{
    [Required(ErrorMessage = "El evento es obligatorio")]
    public string EventoId { get; set; } = "";

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 50 caracteres")]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "El precio es obligatorio")]
    [Range(0.01, 100000, ErrorMessage = "El precio debe estar entre 0.01 y 100000")]
    public decimal? Precio { get; set; }

    [Required(ErrorMessage = "El stock es obligatorio")]
    [Range(1, 100000, ErrorMessage = "El stock debe estar entre 1 y 100000")]
    public int? Stock { get; set; }
}
