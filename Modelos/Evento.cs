namespace TicketSale.Modelos;

public class Evento
{
    public string Id { get; set; } = "EV-" + Guid.NewGuid().ToString("N")[..8].ToUpper();

    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public string Lugar { get; set; } = "";

    public DateTime Fecha { get; set; }

    public string Categoria { get; set; } = "";

    // En vez de borrar un evento lo "apagamos", así las ventas antiguas no se rompen.
    public bool Activo { get; set; } = true;

    public bool EstaDisponible() => Activo && Fecha > DateTime.UtcNow;
}
