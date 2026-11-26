using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketSale.Dtos;
using TicketSale.Modelos;
using TicketSale.Servicios;

namespace TicketSale.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventosController(IServicioEventos servicio) : ControllerBase
{
    // GET api/eventos            -> todos los eventos activos
    // GET api/eventos?buscar=rock -> filtra por nombre, lugar o categoría
    [AllowAnonymous]
    [HttpGet]
    public ActionResult<List<Evento>> ListarActivos(
        [FromQuery] string? buscar,
        [FromQuery, Range(1, 1000000)] int pagina = 1,
        [FromQuery, Range(1, 100)] int tamanoPagina = 20)
    {
        ResultadoPaginado<Evento> resultado = servicio.ListarActivos(buscar, pagina, tamanoPagina);
        AgregarMetadatosPaginacion(resultado);
        return Ok(resultado.Elementos);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public ActionResult<Evento> BuscarPorId(string id)
    {
        return Ok(servicio.BuscarPorId(id));
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ProducesResponseType(typeof(Evento), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public ActionResult<Evento> Crear(EventoRequest request)
    {
        Evento nuevo = servicio.Crear(request);
        return Created($"/api/eventos/{nuevo.Id}", nuevo);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{id}")]
    public ActionResult<Evento> Actualizar(string id, EventoRequest request)
    {
        return Ok(servicio.Actualizar(id, request));
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id}")]
    public IActionResult Desactivar(string id)
    {
        servicio.Desactivar(id);
        return NoContent();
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
