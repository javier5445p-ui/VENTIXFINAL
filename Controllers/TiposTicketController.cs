using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketSale.Dtos;
using TicketSale.Modelos;
using TicketSale.Servicios;

namespace TicketSale.Controllers;

[ApiController]
[Route("api/tickets")]
public class TiposTicketController(IServicioTiposTicket servicio) : ControllerBase
{
    // GET api/tickets?eventoId=...  -> tipos de entrada de un evento
    [AllowAnonymous]
    [HttpGet]
    public ActionResult<List<TipoTicket>> ListarPorEvento([FromQuery] string eventoId)
    {
        return Ok(servicio.ListarPorEvento(eventoId));
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public ActionResult<TipoTicket> BuscarPorId(string id)
    {
        return Ok(servicio.BuscarPorId(id));
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public ActionResult<TipoTicket> Crear(CrearTipoTicketRequest request)
    {
        TipoTicket nuevo = servicio.Crear(request);
        return Created($"/api/tickets/{nuevo.Id}", nuevo);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{id}")]
    public ActionResult<TipoTicket> Actualizar(string id, ActualizarTipoTicketRequest request)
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
}
