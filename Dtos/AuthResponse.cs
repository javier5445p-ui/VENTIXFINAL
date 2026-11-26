namespace TicketSale.Dtos;

public class AuthResponse(string token, string clienteId, string nombre, string rol)
{
    public string Token { get; } = token;
    public string ClienteId { get; } = clienteId;
    public string Nombre { get; } = nombre;
    public string Rol { get; } = rol;
}
