using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketSale.Dtos;
using TicketSale.Modelos;
using TicketSale.Servicios;

namespace TicketSale.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController(IServicioClientes servicio) : ControllerBase
{
    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public ActionResult<List<Cliente>> ListarClientes(
        [FromQuery, Range(1, 1000000)] int pagina = 1,
        [FromQuery, Range(1, 100)] int tamanoPagina = 20)
    {
        ResultadoPaginado<Cliente> resultado = servicio.ListarClientes(pagina, tamanoPagina);
        AgregarMetadatosPaginacion(resultado);
        return Ok(resultado.Elementos);
    }

    [Authorize(Roles = "Cliente")]
    [HttpGet("me")]
    public ActionResult<Cliente> MiPerfil()
    {
        string clienteId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        return Ok(servicio.BuscarPorId(clienteId));
    }

    [Authorize(Roles = "Cliente")]
    [HttpPut("me")]
    public ActionResult<Cliente> ActualizarMiPerfil(ActualizarClienteRequest request)
    {
        string clienteId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        return Ok(servicio.Actualizar(clienteId, request));
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet("{id}")]
    public ActionResult<Cliente> BuscarPorId(string id)
    {
        return Ok(servicio.BuscarPorId(id));
    }

    [AllowAnonymous]
    [HttpPost]
    public ActionResult<Cliente> Registrar(CrearClienteRequest request)
    {
        Cliente nuevo = servicio.Registrar(request);
        return Created($"/api/clientes/{nuevo.Id}", nuevo);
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
