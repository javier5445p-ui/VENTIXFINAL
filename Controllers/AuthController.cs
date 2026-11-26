using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketSale.Dtos;
using TicketSale.Servicios;

namespace TicketSale.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IServicioAuth servicioAuth) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public ActionResult<AuthResponse> Login(LoginRequest request)
    {
        return Ok(servicioAuth.Login(request));
    }

    [Authorize(Roles = "Administrador,Cliente")]
    [HttpGet("me")]
    public ActionResult<object> Me()
    {
        return Ok(new
        {
            ClienteId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
            Nombre = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value,
            Rol = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value,
            Email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
        });
    }
}
