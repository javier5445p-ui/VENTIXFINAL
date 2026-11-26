using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSale.Modelos;

// Un tipo de entrada de un evento. Ejemplo: "VIP", "General".
public class TipoTicket
{
    public string Id { get; set; } = "TT-" + Guid.NewGuid().ToString("N")[..8].ToUpper();

    public string EventoId { get; set; } = "";

    public string Nombre { get; set; } = "";

    [Column(TypeName = "decimal(10,2)")]
    public decimal Precio { get; set; }

    public int StockInicial { get; set; }
    public int StockDisponible { get; set; }
    public bool Activo { get; set; } = true;
}
