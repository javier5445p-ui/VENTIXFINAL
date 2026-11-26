using TicketSale.Modelos;

namespace TicketSale.Dtos;

// Lo que se devuelve al comprar: la venta y los tickets generados.
public class CompraResponse(Venta venta, List<TicketEmitido> tickets)
{
    public Venta Venta { get; } = venta;
    public List<TicketEmitido> Tickets { get; } = tickets;
}
