using System.Text.Json.Serialization;

namespace TicketSale.Modelos;

public class Cliente
{
    public string Id { get; set; } = "CL-" + Guid.NewGuid().ToString("N")[..8].ToUpper();

    public string Nombre { get; set; } = "";
    public string Correo { get; set; } = "";

    [JsonIgnore]
    public string PasswordHash { get; set; } = "";
    public string Rol { get; set; } = "Cliente";
    public bool Activo { get; set; } = true;
}
