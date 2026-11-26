using TicketSale.Excepciones;
using TicketSale.Modelos;
using TicketSale.Repositorios;

namespace TicketSale.Servicios;

public class ServicioTickets(IRepositorioTickets repositorio) : IServicioTickets
{
    public List<TicketEmitido> ListarTodos()
    {
        return repositorio.ListarTodos();
    }

    public List<TicketEmitido> ListarPorCliente(string clienteId)
    {
        return repositorio.ListarPorCliente(clienteId);
    }

    public TicketEmitido BuscarPorId(string id)
    {
        TicketEmitido? ticket = repositorio.BuscarPorId(id) ?? throw new RecursoNoEncontradoException("No existe el ticket indicado");
        return ticket;
    }
}
