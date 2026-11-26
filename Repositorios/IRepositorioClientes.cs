using TicketSale.Modelos;
using TicketSale.Dtos;

namespace TicketSale.Repositorios;

public interface IRepositorioClientes
{
    void Agregar(Cliente cliente);
    Cliente? BuscarPorId(string id);
    Cliente? BuscarPorCorreo(string correo);
    ResultadoPaginado<Cliente> ListarClientes(int pagina, int tamanoPagina);
}
