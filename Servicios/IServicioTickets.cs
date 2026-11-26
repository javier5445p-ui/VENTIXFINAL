using TicketSale.Modelos;

namespace TicketSale.Servicios;

public interface IServicioTickets
{
    List<TicketEmitido> ListarTodos();
    List<TicketEmitido> ListarPorCliente(string clienteId);
    TicketEmitido BuscarPorId(string id);
}
