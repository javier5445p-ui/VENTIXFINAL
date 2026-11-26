using Microsoft.EntityFrameworkCore;
using TicketSale.Data;
using TicketSale.Modelos;

namespace TicketSale.Repositorios;

public class RepositorioTickets(TicketSaleDbContext contexto) : IRepositorioTickets
{
    public void Agregar(TicketEmitido ticket)
    {
        contexto.TicketsEmitidos.Add(ticket);
    }

    public TicketEmitido? BuscarPorId(string id)
    {
        return contexto.TicketsEmitidos.FirstOrDefault(t => t.Id == id);
    }

    public List<TicketEmitido> ListarTodos()
    {
        return contexto.TicketsEmitidos.ToList();
    }

    public List<TicketEmitido> ListarPorCliente(string clienteId)
    {
        return contexto.TicketsEmitidos.Where(t => t.ClienteId == clienteId).ToList();
    }

    public void EliminarPorVenta(string ventaId)
    {
        contexto.TicketsEmitidos.Where(t => t.VentaId == ventaId).ExecuteDelete();
    }

    public void AnularPorVenta(string ventaId)
    {
        contexto.TicketsEmitidos
            .Where(t => t.VentaId == ventaId)
            .ExecuteUpdate(s => s.SetProperty(t => t.Estado, "Anulado"));
    }
}
