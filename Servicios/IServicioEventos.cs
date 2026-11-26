using TicketSale.Dtos;
using TicketSale.Modelos;

namespace TicketSale.Servicios;

public interface IServicioEventos
{
    ResultadoPaginado<Evento> ListarActivos(string? buscar, int pagina, int tamanoPagina);
    Evento BuscarPorId(string id);
    Evento Crear(EventoRequest request);
    Evento Actualizar(string id, EventoRequest request);
    void Desactivar(string id);
}
