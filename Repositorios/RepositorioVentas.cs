using Microsoft.EntityFrameworkCore;
using TicketSale.Data;
using TicketSale.Dtos;
using TicketSale.Modelos;

namespace TicketSale.Repositorios;

public class RepositorioVentas(TicketSaleDbContext contexto) : IRepositorioVentas
{
    public void Agregar(Venta venta)
    {
        contexto.Ventas.Add(venta);
    }

    public Venta? BuscarPorId(string id)
    {
        return contexto.Ventas.FirstOrDefault(v => v.Id == id);
    }

    public Venta? BuscarPorIdYCliente(string id, string clienteId)
    {
        return contexto.Ventas.FirstOrDefault(v => v.Id == id && v.ClienteId == clienteId);
    }

    public ResultadoPaginado<Venta> ListarTodas(int pagina, int tamanoPagina)
    {
        IQueryable<Venta> consulta = contexto.Ventas;
        int total = consulta.Count();
        List<Venta> elementos = consulta
            .OrderByDescending(v => v.Fecha)
            .ThenBy(v => v.Id)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToList();
        return new ResultadoPaginado<Venta>(elementos, pagina, tamanoPagina, total);
    }

    public ResultadoPaginado<Venta> ListarPorCliente(string clienteId, int pagina, int tamanoPagina)
    {
        IQueryable<Venta> consulta = contexto.Ventas
            .Where(v => v.ClienteId == clienteId)
            .OrderByDescending(v => v.Fecha)
            .ThenBy(v => v.Id);
        int total = consulta.Count();
        List<Venta> elementos = consulta
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToList();
        return new ResultadoPaginado<Venta>(elementos, pagina, tamanoPagina, total);
    }

    public VentaDetalleResponse? BuscarDetallePorId(string id, string? clienteId)
    {
        IQueryable<Venta> consulta = contexto.Ventas
            .Include(v => v.Tickets);
        if (clienteId != null)
        {
            consulta = consulta.Where(v => v.ClienteId == clienteId);
        }

        var detalle = consulta
            .Where(v => v.Id == id)
            .Select(v => new
            {
                Venta = v,
                ClienteNombre = v.Cliente.Nombre,
                ClienteCorreo = v.Cliente.Correo
            })
            .FirstOrDefault();

        if (detalle == null)
        {
            return null;
        }

        Venta venta = detalle.Venta;
        return new VentaDetalleResponse(
            venta.Id,
            venta.ClienteId,
            detalle.ClienteNombre,
            detalle.ClienteCorreo,
            venta.EventoNombre,
            venta.TipoTicketNombre,
            venta.Cantidad,
            venta.PrecioUnitario,
            venta.Total,
            venta.Estado,
            venta.Fecha,
            venta.Tickets.ToList());
    }

    public bool IntentarCancelar(string id, string? clienteId)
    {
        IQueryable<Venta> consulta = contexto.Ventas
            .Where(v => v.Id == id && v.Estado == "Pagado");
        if (clienteId != null)
        {
            consulta = consulta.Where(v => v.ClienteId == clienteId);
        }

        return consulta.ExecuteUpdate(s => s.SetProperty(v => v.Estado, "Cancelada")) > 0;
    }
    public void Eliminar(string id)
    {
        contexto.Ventas.Where(v => v.Id == id).ExecuteDelete();
    }
}
