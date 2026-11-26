using System.ComponentModel.DataAnnotations;

namespace TicketSale.Dtos;

public class CrearVentaRequest
{
    [Required(ErrorMessage = "El tipo de ticket es obligatorio")]
    public string TipoTicketId { get; set; } = "";

    [Required(ErrorMessage = "La cantidad es obligatoria")]
    [Range(1, 10, ErrorMessage = "Puede comprar entre 1 y 10 entradas")]
    public int? Cantidad { get; set; }
}
