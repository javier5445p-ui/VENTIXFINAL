using TicketSale.Data;
using TicketSale.Dtos;
using TicketSale.Modelos;

namespace TicketSale.Repositorios;

public class RepositorioEventos(TicketSaleDbContext contexto) : IRepositorioEventos
{
    public void Agregar(Evento evento)
    {
        contexto.Eventos.Add(evento);
    }

    public Evento? BuscarPorId(string id)
    {
        return contexto.Eventos.FirstOrDefault(e => e.Id == id);
    }

    public ResultadoPaginado<Evento> ListarActivos(string? buscar, int pagina, int tamanoPagina)
    {
        IQueryable<Evento> consulta = contexto.Eventos.Where(e => e.Activo);
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            string termino = buscar.Trim();
            consulta = consulta.Where(e =>
                e.Nombre.Contains(termino) ||
                e.Lugar.Contains(termino) ||
                e.Categoria.Contains(termino));
        }

        int total = consulta.Count();
        List<Evento> elementos = consulta
            .OrderBy(e => e.Fecha)
            .ThenBy(e => e.Id)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToList();
        return new ResultadoPaginado<Evento>(elementos, pagina, tamanoPagina, total);
    }
}
