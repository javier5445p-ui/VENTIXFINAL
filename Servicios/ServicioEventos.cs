using System.Globalization;
using TicketSale.Data;
using TicketSale.Dtos;
using TicketSale.Excepciones;
using TicketSale.Modelos;
using TicketSale.Repositorios;

namespace TicketSale.Servicios;

public class ServicioEventos(IRepositorioEventos repositorio, IUnitOfWork unidadDeTrabajo) : IServicioEventos
{
    public ResultadoPaginado<Evento> ListarActivos(string? buscar, int pagina, int tamanoPagina)
    {
        return repositorio.ListarActivos(buscar, pagina, tamanoPagina);
    }

    public Evento BuscarPorId(string id)
    {
        Evento? evento = repositorio.BuscarPorId(id);

        // Un evento desactivado se trata como si no existiera.
        if (evento == null || evento.Activo == false)
        {
            throw new RecursoNoEncontradoException("No existe el evento indicado");
        }
        return evento;
    }

    public Evento Crear(EventoRequest request)
    {
        DateTime fecha = ConvertirFechaAUtc(request.Fecha!);
        if (fecha <= DateTime.UtcNow)
        {
            throw new ArgumentException("La fecha del evento debe ser futura");
        }

        Evento nuevo = new()
        {
            Nombre = request.Nombre.Trim(),
            Descripcion = request.Descripcion.Trim(),
            Lugar = request.Lugar.Trim(),
            Fecha = fecha,
            Categoria = request.Categoria.Trim()
        };
        repositorio.Agregar(nuevo);
        unidadDeTrabajo.SaveChanges();
        return nuevo;
    }

    public Evento Actualizar(string id, EventoRequest request)
    {
        Evento evento = BuscarPorId(id);   // si no existe, ya lanza el 404

        // Primero se valida todo y recién después se modifica el evento.
        DateTime fecha = ConvertirFechaAUtc(request.Fecha!);
        if (fecha <= DateTime.UtcNow)
        {
            throw new ArgumentException("La fecha del evento debe ser futura");
        }

        evento.Nombre = request.Nombre.Trim();
        evento.Descripcion = request.Descripcion.Trim();
        evento.Lugar = request.Lugar.Trim();
        evento.Fecha = fecha;
        evento.Categoria = request.Categoria.Trim();
        unidadDeTrabajo.SaveChanges();
        return evento;
    }

    private static DateTime ConvertirFechaAUtc(string fecha)
    {
        string fechaConZona = TieneZonaHoraria(fecha) ? fecha : $"{fecha}-05:00";
        if (!DateTimeOffset.TryParse(
                fechaConZona,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTimeOffset fechaConOffset))
        {
            throw new ArgumentException(
                "La fecha debe tener un formato ISO 8601, por ejemplo 2027-08-14T16:00:00");
        }

        return fechaConOffset.UtcDateTime;
    }

    private static bool TieneZonaHoraria(string fecha)
    {
        if (fecha.EndsWith('Z') || fecha.EndsWith('z'))
        {
            return true;
        }

        int separadorFechaHora = fecha.IndexOf('T');
        int signoZona = fecha.LastIndexOfAny(['+', '-']);
        return separadorFechaHora >= 0 &&
            signoZona > separadorFechaHora &&
            fecha.Length - signoZona == 6 &&
            fecha[signoZona + 3] == ':';
    }

    // "Eliminar" = desactivar. No se borra para no perder el historial de ventas.
    public void Desactivar(string id)
    {
        Evento evento = BuscarPorId(id);
        evento.Activo = false;
        unidadDeTrabajo.SaveChanges();
    }
}
