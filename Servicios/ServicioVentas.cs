using TicketSale.Data;
using TicketSale.Dtos;
using TicketSale.Excepciones;
using TicketSale.Modelos;
using TicketSale.Repositorios;

namespace TicketSale.Servicios;

public class ServicioVentas(
    IRepositorioClientes repositorioClientes,
    IRepositorioTiposTicket repositorioTipos,
    IRepositorioEventos repositorioEventos,
    IRepositorioVentas repositorioVentas,
    IRepositorioTickets repositorioTickets,
    IUnitOfWork unidadDeTrabajo) : IServicioVentas
{
    public CompraResponse Comprar(string clienteId, CrearVentaRequest request)
    {
        int cantidad = request.Cantidad ?? 0;
        Cliente cliente = repositorioClientes.BuscarPorId(clienteId)
            ?? throw new RecursoNoEncontradoException("No existe el cliente indicado");
        TipoTicket tipo = repositorioTipos.BuscarPorId(request.TipoTicketId)
            ?? throw new RecursoNoEncontradoException("No existe el tipo de ticket indicado");
        Evento evento = repositorioEventos.BuscarPorId(tipo.EventoId)
            ?? throw new RecursoNoEncontradoException("No existe el evento del ticket");

        if (tipo.Activo == false || evento.EstaDisponible() == false)
        {
            throw new ArgumentException("Este ticket ya no está a la venta");
        }

        Venta venta = null!;
        List<TicketEmitido> tickets = [];
        unidadDeTrabajo.ExecuteInTransaction(() =>
        {
            if (!repositorioTipos.DescontarStock(request.TipoTicketId, cantidad))
            {
                throw new ConflictoException($"No hay suficientes entradas '{tipo.Nombre}' disponibles");
            }

            venta = new Venta
            {
                ClienteId = cliente.Id,
                TipoTicketId = tipo.Id,
                EventoNombre = evento.Nombre,
                TipoTicketNombre = tipo.Nombre,
                Cantidad = cantidad,
                PrecioUnitario = tipo.Precio,
                Total = tipo.Precio * cantidad,
                Estado = "Pagado"
            };
            repositorioVentas.Agregar(venta);

            for (int i = 0; i < cantidad; i++)
            {
                TicketEmitido ticket = new()
                {
                    VentaId = venta.Id,
                    ClienteId = cliente.Id,
                    EventoNombre = evento.Nombre,
                    TipoTicketNombre = tipo.Nombre,
                    Codigo = GenerarCodigo()
                };
                repositorioTickets.Agregar(ticket);
                tickets.Add(ticket);
            }
        });

        return new CompraResponse(venta, tickets);
    }

    public Venta BuscarPorId(string id)
    {
        Venta? venta = repositorioVentas.BuscarPorId(id)
            ?? throw new RecursoNoEncontradoException("No existe la venta indicada");
        return venta;
    }

    public Venta? BuscarPorIdYCliente(string id, string clienteId)
    {
        return repositorioVentas.BuscarPorIdYCliente(id, clienteId);
    }

    public VentaDetalleResponse? BuscarDetallePorId(string id, string? clienteId)
    {
        return repositorioVentas.BuscarDetallePorId(id, clienteId);
    }

    public ResultadoPaginado<Venta> ListarTodas(int pagina, int tamanoPagina)
    {
        return repositorioVentas.ListarTodas(pagina, tamanoPagina);
    }

    public ResultadoPaginado<Venta> ListarPorCliente(string clienteId, int pagina, int tamanoPagina)
    {
        return repositorioVentas.ListarPorCliente(clienteId, pagina, tamanoPagina);
    }

    public void Cancelar(string id, string? clienteId)
    {
        unidadDeTrabajo.ExecuteInTransaction(() =>
        {
            Venta? venta = clienteId is null
                ? repositorioVentas.BuscarPorId(id)
                : repositorioVentas.BuscarPorIdYCliente(id, clienteId);

            if (venta is null)
            {
                throw new RecursoNoEncontradoException("No existe la venta indicada");
            }

            if (!repositorioVentas.IntentarCancelar(id, clienteId))
            {
                throw new ConflictoException("La venta ya fue cancelada");
            }

            repositorioTickets.AnularPorVenta(venta.Id);
            repositorioTipos.DevolverStock(venta.TipoTicketId, venta.Cantidad);
        });
    }

    private static string GenerarCodigo()
    {
        return "TK-" + Guid.NewGuid().ToString("N")[..8].ToUpper();
    }
}
