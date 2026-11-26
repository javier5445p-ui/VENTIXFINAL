using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketSale.Dtos;
using TicketSale.Excepciones;
using TicketSale.Modelos;
using TicketSale.Servicios;

namespace TicketSale.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VentasController(IServicioVentas servicio) : ControllerBase
{
    [Authorize(Roles = "Administrador")]
    [HttpGet]
    [ProducesResponseType(typeof(List<Venta>), StatusCodes.Status200OK)]
    public ActionResult<List<Venta>> ListarTodas(
        [FromQuery, Range(1, 1000000)] int pagina = 1,
        [FromQuery, Range(1, 100)] int tamanoPagina = 20)
    {
        ResultadoPaginado<Venta> resultado = servicio.ListarTodas(pagina, tamanoPagina);
        AgregarMetadatosPaginacion(resultado);
        return Ok(resultado.Elementos);
    }

    [Authorize(Roles = "Cliente")]
    [HttpPost]
    [ProducesResponseType(typeof(CompraResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public ActionResult<CompraResponse> Comprar(CrearVentaRequest request)
    {
        CompraResponse compra = servicio.Comprar(ObtenerIdAutenticado(), request);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = compra.Venta.Id }, compra);
    }

    [Authorize(Roles = "Administrador,Cliente")]
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Venta), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public ActionResult<Venta> ObtenerPorId(string id)
    {
        if (User.IsInRole("Administrador"))
        {
            return Ok(servicio.BuscarPorId(id));
        }

        // Un cliente solo ve sus ventas; la de otro cliente se responde 404 (evita adivinar ids).
        Venta venta = servicio.BuscarPorIdYCliente(id, ObtenerIdAutenticado())
            ?? throw new RecursoNoEncontradoException("No existe la venta indicada");
        return Ok(venta);
    }

    [Authorize(Roles = "Administrador,Cliente")]
    [HttpGet("{id}/detalle")]
    [ProducesResponseType(typeof(VentaDetalleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public ActionResult<VentaDetalleResponse> ObtenerDetalle(string id)
    {
        string? clienteId = User.IsInRole("Administrador") ? null : ObtenerIdAutenticado();
        VentaDetalleResponse? detalle = servicio.BuscarDetallePorId(id, clienteId)
            ?? throw new RecursoNoEncontradoException("No existe la venta indicada");
        return Ok(detalle);
    }

    // GET api/ventas/cliente/{clienteId} -> las compras de un cliente
    [Authorize(Roles = "Administrador,Cliente")]
    [HttpGet("cliente/{clienteId}")]
    public ActionResult<List<Venta>> ListarPorCliente(
        string clienteId,
        [FromQuery, Range(1, 1000000)] int pagina = 1,
        [FromQuery, Range(1, 100)] int tamanoPagina = 20)
    {
        if (User.IsInRole("Cliente") && clienteId != ObtenerIdAutenticado())
        {
            throw new RecursoNoEncontradoException("No existe el recurso indicado");
        }

        ResultadoPaginado<Venta> resultado = servicio.ListarPorCliente(clienteId, pagina, tamanoPagina);
        AgregarMetadatosPaginacion(resultado);
        return Ok(resultado.Elementos);
    }

    // DELETE api/ventas/{id} -> cancela la venta (no la borra): anula los tickets y devuelve el stock
    [Authorize(Roles = "Administrador,Cliente")]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public IActionResult Cancelar(string id)
    {
        string? clienteId = User.IsInRole("Administrador") ? null : ObtenerIdAutenticado();
        servicio.Cancelar(id, clienteId);
        return NoContent();
    }

    private string ObtenerIdAutenticado()
    {
        string? clienteId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(clienteId))
        {
            throw new AutorizacionException("El token de usuario no contiene un identificador válido");
        }

        return clienteId;
    }

    private void AgregarMetadatosPaginacion<T>(ResultadoPaginado<T> resultado)
    {
        Response.Headers["X-Pagina"] = resultado.Pagina.ToString();
        Response.Headers["X-Tamano-Pagina"] = resultado.TamanoPagina.ToString();
        Response.Headers["X-Total-Elementos"] = resultado.TotalElementos.ToString();
        Response.Headers["X-Total-Paginas"] = Math.Ceiling(
            (double)resultado.TotalElementos / resultado.TamanoPagina).ToString();
    }
}
