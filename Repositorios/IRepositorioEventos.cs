using TicketSale.Modelos;
using TicketSale.Dtos;

namespace TicketSale.Repositorios;

public interface IRepositorioEventos
{
    void Agregar(Evento evento);
    Evento? BuscarPorId(string id);
    ResultadoPaginado<Evento> ListarActivos(string? buscar, int pagina, int tamanoPagina);
}
