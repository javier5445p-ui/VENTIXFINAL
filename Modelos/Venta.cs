using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace TicketSale.Modelos;

public class Venta
{
    public string Id { get; set; } = "VT-" + Guid.NewGuid().ToString("N")[..8].ToUpper();

    public string ClienteId { get; set; } = "";
    public string TipoTicketId { get; set; } = "";

    // Guardamos una COPIA de los nombres y del precio al momento de comprar.
    // Si el administrador cambia el precio después, esta venta no cambia.
    public string EventoNombre { get; set; } = "";
    public string TipoTicketNombre { get; set; } = "";

    public int Cantidad { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecioUnitario { get; set; }

    [Column(TypeName = "decimal(12,2)")]
    public decimal Total { get; set; }

    public string Estado { get; set; } = "Pagado";

    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public Cliente Cliente { get; set; } = null!;

    [JsonIgnore]
    public ICollection<TicketEmitido> Tickets { get; set; } = new List<TicketEmitido>();
}
