using TicketSale.Modelos;

namespace TicketSale.Dtos;

public record VentaDetalleResponse(
    string Id,
    string ClienteId,
    string ClienteNombre,
    string ClienteCorreo,
    string EventoNombre,
    string TipoTicketNombre,
    int Cantidad,
    decimal PrecioUnitario,
    decimal Total,
    string Estado,
    DateTime Fecha,
    List<TicketEmitido> Tickets);
