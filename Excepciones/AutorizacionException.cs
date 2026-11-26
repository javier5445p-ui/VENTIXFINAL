namespace TicketSale.Excepciones;

public class AutorizacionException : Exception
{
    public AutorizacionException(string mensaje) : base(mensaje)
    {
    }
}
