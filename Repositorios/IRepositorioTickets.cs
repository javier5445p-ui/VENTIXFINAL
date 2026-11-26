using TicketSale.Modelos;

namespace TicketSale.Repositorios;

public interface IRepositorioTickets
{
    void Agregar(TicketEmitido ticket);
    TicketEmitido? BuscarPorId(string id);
    List<TicketEmitido> ListarTodos();
    List<TicketEmitido> ListarPorCliente(string clienteId);
    void EliminarPorVenta(string ventaId);
    void AnularPorVenta(string ventaId);
}
