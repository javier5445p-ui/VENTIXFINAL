using TicketSale.Modelos;

namespace TicketSale.Repositorios;

public interface IRepositorioTiposTicket
{
    void Agregar(TipoTicket tipo);
    TipoTicket? BuscarPorId(string id);
    List<TipoTicket> ListarPorEvento(string eventoId);
    bool DescontarStock(string id, int cantidad);
    void DevolverStock(string id, int cantidad);
}
