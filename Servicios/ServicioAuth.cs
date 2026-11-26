using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TicketSale.Dtos;
using TicketSale.Excepciones;
using TicketSale.Modelos;

namespace TicketSale.Servicios;

public class ServicioAuth(IServicioClientes servicioClientes, IConfiguration configuration) : IServicioAuth
{
    public AuthResponse Login(LoginRequest request)
    {
        string correo = request.Correo.Trim().ToLower();
        Cliente? cliente = servicioClientes.BuscarPorCorreo(correo)
            ?? throw new AutorizacionException("Credenciales inválidas");

        if (!cliente.Activo || string.IsNullOrWhiteSpace(cliente.PasswordHash) || !BCrypt.Net.BCrypt.Verify(request.Password, cliente.PasswordHash))
        {
            throw new AutorizacionException("Credenciales inválidas");
        }

        string token = GenerarJwt(cliente);
        return new AuthResponse(token, cliente.Id, cliente.Nombre, cliente.Rol);
    }

    public void CrearAdminPorDefecto()
    {
        string nombre = configuration["Admin:Nombre"] ?? "Administrador";
        string correo = (configuration["Admin:Correo"] ?? "admin@ticketsale.local").Trim().ToLower();
        string password = configuration["Admin:Password"] ?? "Admin123!";

        servicioClientes.CrearAdminPorDefecto(nombre, correo, password);
    }

    private string GenerarJwt(Cliente cliente)
    {
        string clave = configuration["Jwt:ClaveSecreta"] ?? "ClaveSuperSecretaTicketSale2026!MuySegura123";
        string issuer = configuration["Jwt:Issuer"] ?? "TicketSale";
        string audience = configuration["Jwt:Audience"] ?? "TicketSaleUsers";
        int duracionMinutos = int.TryParse(configuration["Jwt:DuracionMinutos"], out int valor) ? valor : 120;

        List<Claim> claims =
        [
            new Claim(JwtRegisteredClaimNames.Sub, cliente.Id),
            new Claim(ClaimTypes.NameIdentifier, cliente.Id),
            new Claim(ClaimTypes.Name, cliente.Nombre),
            new Claim(ClaimTypes.Email, cliente.Correo),
            new Claim(ClaimTypes.Role, cliente.Rol)
        ];

        SymmetricSecurityKey key = new(Encoding.UTF8.GetBytes(clave));
        SigningCredentials creds = new(key, SecurityAlgorithms.HmacSha256);

        JwtSecurityToken token = new(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(duracionMinutos),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
