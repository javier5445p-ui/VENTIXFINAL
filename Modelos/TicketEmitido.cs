namespace TicketSale.Modelos;

// Una entrada individual. Si se compran 2 tickets, se crean 2 filas de este tipo.
public class TicketEmitido
{
    public string Id { get; set; } = "TE-" + Guid.NewGuid().ToString("N")[..8].ToUpper();

    public string VentaId { get; set; } = "";
    public string ClienteId { get; set; } = "";

    public string EventoNombre { get; set; } = "";
    public string TipoTicketNombre { get; set; } = "";

    // Este código es el que el front convierte en QR.
    public string Codigo { get; set; } = "";

    public string Estado { get; set; } = "Valido";
}
