using Microsoft.EntityFrameworkCore;
using TicketSale.Data;
using TicketSale.Modelos;

namespace TicketSale.Repositorios;

public class RepositorioTiposTicket(TicketSaleDbContext contexto) : IRepositorioTiposTicket
{
    public void Agregar(TipoTicket tipo)
    {
        contexto.TiposTicket.Add(tipo);
    }

    public TipoTicket? BuscarPorId(string id)
    {
        return contexto.TiposTicket.FirstOrDefault(t => t.Id == id);
    }

    public List<TipoTicket> ListarPorEvento(string eventoId)
    {
        return contexto.TiposTicket
            .Where(t => t.EventoId == eventoId && t.Activo)
            .ToList();
    }

    public bool DescontarStock(string id, int cantidad)
    {
        // Un solo UPDATE con la condición "stock >= cantidad": revisar y restar es una sola operación
        // en la base de datos, así que si dos personas compran a la vez nunca se vende de más.
        int filasCambiadas = contexto.TiposTicket
            .Where(t => t.Id == id && t.StockDisponible >= cantidad)
            .ExecuteUpdate(s => s.SetProperty(t => t.StockDisponible, t => t.StockDisponible - cantidad));

        return filasCambiadas > 0;
    }

    public void DevolverStock(string id, int cantidad)
    {
        contexto.TiposTicket
            .Where(t => t.Id == id)
            .ExecuteUpdate(s => s.SetProperty(t => t.StockDisponible, t => t.StockDisponible + cantidad));
    }
}
