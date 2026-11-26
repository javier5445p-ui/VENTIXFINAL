using TicketSale.Dtos;
using TicketSale.Modelos;

namespace TicketSale.Servicios;

public interface IServicioTiposTicket
{
    List<TipoTicket> ListarPorEvento(string eventoId);
    TipoTicket BuscarPorId(string id);
    TipoTicket Crear(CrearTipoTicketRequest request);
    TipoTicket Actualizar(string id, ActualizarTipoTicketRequest request);
    void Desactivar(string id);
}
