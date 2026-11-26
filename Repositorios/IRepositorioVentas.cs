using TicketSale.Modelos;
using TicketSale.Dtos;

namespace TicketSale.Repositorios;

public interface IRepositorioVentas
{
    void Agregar(Venta venta);
    Venta? BuscarPorId(string id);
    Venta? BuscarPorIdYCliente(string id, string clienteId);
    ResultadoPaginado<Venta> ListarTodas(int pagina, int tamanoPagina);
    ResultadoPaginado<Venta> ListarPorCliente(string clienteId, int pagina, int tamanoPagina);
    VentaDetalleResponse? BuscarDetallePorId(string id, string? clienteId);
    bool IntentarCancelar(string id, string? clienteId);
    void Eliminar(string id);
}
