using TicketSale.Dtos;
using TicketSale.Modelos;

namespace TicketSale.Servicios;

public interface IServicioClientes
{
    Cliente Registrar(CrearClienteRequest request);
    Cliente BuscarPorId(string id);
    ResultadoPaginado<Cliente> ListarClientes(int pagina, int tamanoPagina);
    Cliente Actualizar(string id, ActualizarClienteRequest request);
    Cliente? BuscarPorCorreo(string correo);
    void CrearAdminPorDefecto(string nombre, string correo, string password);
}
