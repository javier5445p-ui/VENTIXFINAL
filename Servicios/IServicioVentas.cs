using TicketSale.Dtos;
using TicketSale.Modelos;

namespace TicketSale.Servicios;

public interface IServicioVentas
{
    CompraResponse Comprar(string clienteId, CrearVentaRequest request);
    Venta BuscarPorId(string id);
    Venta? BuscarPorIdYCliente(string id, string clienteId);
    ResultadoPaginado<Venta> ListarTodas(int pagina, int tamanoPagina);
    ResultadoPaginado<Venta> ListarPorCliente(string clienteId, int pagina, int tamanoPagina);
    VentaDetalleResponse? BuscarDetallePorId(string id, string? clienteId);

    // clienteId = null -> cancela un administrador (cualquier venta).
    // clienteId con valor -> cancela un cliente (solo si la venta es suya).
    void Cancelar(string id, string? clienteId);
}
