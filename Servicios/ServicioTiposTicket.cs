using TicketSale.Data;
using TicketSale.Dtos;
using TicketSale.Excepciones;
using TicketSale.Modelos;
using TicketSale.Repositorios;

namespace TicketSale.Servicios;

public class ServicioTiposTicket(
    IRepositorioTiposTicket repositorio,
    IRepositorioEventos repositorioEventos,
    IUnitOfWork unidadDeTrabajo) : IServicioTiposTicket
{
    public List<TipoTicket> ListarPorEvento(string eventoId)
    {
        Evento? evento = repositorioEventos.BuscarPorId(eventoId);
        if (evento == null || evento.Activo == false)
        {
            throw new RecursoNoEncontradoException("No existe el evento indicado");
        }

        return repositorio.ListarPorEvento(eventoId);
    }

    public TipoTicket BuscarPorId(string id)
    {
        TipoTicket? tipo = repositorio.BuscarPorId(id);

        if (tipo == null || tipo.Activo == false)
        {
            throw new RecursoNoEncontradoException("No existe el tipo de ticket indicado");
        }
        return tipo;
    }

    public TipoTicket Crear(CrearTipoTicketRequest request)
    {
        // El evento tiene que existir y estar activo.
        Evento? evento = repositorioEventos.BuscarPorId(request.EventoId);
        if (evento == null || evento.Activo == false)
        {
            throw new RecursoNoEncontradoException("No existe el evento indicado");
        }

        int stock = request.Stock ?? 0;
        TipoTicket nuevo = new()
        {
            EventoId = request.EventoId,
            Nombre = request.Nombre.Trim(),
            Precio = request.Precio ?? 0,
            StockInicial = stock,
            StockDisponible = stock
        };
        repositorio.Agregar(nuevo);
        unidadDeTrabajo.SaveChanges();
        return nuevo;
    }

    // Cambiar el precio solo afecta compras futuras: las ventas guardan su propio precio.
    public TipoTicket Actualizar(string id, ActualizarTipoTicketRequest request)
    {
        TipoTicket tipo = BuscarPorId(id);
        tipo.Nombre = request.Nombre.Trim();
        tipo.Precio = request.Precio ?? 0;
        unidadDeTrabajo.SaveChanges();
        return tipo;
    }

    public void Desactivar(string id)
    {
        TipoTicket tipo = BuscarPorId(id);
        tipo.Activo = false;
        unidadDeTrabajo.SaveChanges();
    }
}
