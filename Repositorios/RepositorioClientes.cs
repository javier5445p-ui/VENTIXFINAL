using TicketSale.Data;
using TicketSale.Dtos;
using TicketSale.Modelos;

namespace TicketSale.Repositorios;

public class RepositorioClientes(TicketSaleDbContext contexto) : IRepositorioClientes
{
    public void Agregar(Cliente cliente)
    {
        contexto.Clientes.Add(cliente);
    }

    public Cliente? BuscarPorId(string id)
    {
        return contexto.Clientes.FirstOrDefault(c => c.Id == id);
    }

    public Cliente? BuscarPorCorreo(string correo)
    {
        return contexto.Clientes.FirstOrDefault(c => c.Correo == correo);
    }

    public ResultadoPaginado<Cliente> ListarClientes(int pagina, int tamanoPagina)
    {
        IQueryable<Cliente> consulta = contexto.Clientes
            .Where(c => c.Rol == "Cliente")
            .OrderBy(c => c.Nombre)
            .ThenBy(c => c.Id);
        int total = consulta.Count();
        List<Cliente> elementos = consulta
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToList();
        return new ResultadoPaginado<Cliente>(elementos, pagina, tamanoPagina, total);
    }
}
