using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketSale.Excepciones;
using TicketSale.Modelos;
using TicketSale.Servicios;

namespace TicketSale.Controllers;

[ApiController]
[Route("api/tickets-emitidos")]
public class TicketsEmitidosController(IServicioTickets servicio) : ControllerBase
{
    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public ActionResult<List<TicketEmitido>> ListarTodos()
    {
        return Ok(servicio.ListarTodos());
    }

    // GET api/tickets-emitidos/cliente/{clienteId} -> los tickets (con su código QR) de un cliente
    [Authorize(Roles = "Administrador,Cliente")]
    [HttpGet("cliente/{clienteId}")]
    public ActionResult<List<TicketEmitido>> ListarPorCliente(string clienteId)
    {
        // Un cliente solo ve lo suyo; lo ajeno se responde 404 (igual que en ventas).
        if (User.IsInRole("Cliente") &&
            clienteId != User.FindFirstValue(ClaimTypes.NameIdentifier))
        {
            throw new RecursoNoEncontradoException("No existe el recurso indicado");
        }

        return Ok(servicio.ListarPorCliente(clienteId));
    }

    [Authorize(Roles = "Administrador,Cliente")]
    [HttpGet("{id}")]
    public ActionResult<TicketEmitido> BuscarPorId(string id)
    {
        TicketEmitido ticket = servicio.BuscarPorId(id);
        if (User.IsInRole("Cliente") &&
            ticket.ClienteId != User.FindFirstValue(ClaimTypes.NameIdentifier))
        {
            throw new RecursoNoEncontradoException("No existe el ticket indicado");
        }

        return Ok(ticket);
    }
}
