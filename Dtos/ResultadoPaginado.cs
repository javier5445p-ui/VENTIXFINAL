namespace TicketSale.Dtos;

public record ResultadoPaginado<T>(List<T> Elementos, int Pagina, int TamanoPagina, int TotalElementos);
