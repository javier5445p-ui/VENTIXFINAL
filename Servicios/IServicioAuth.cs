using TicketSale.Dtos;

namespace TicketSale.Servicios;

public interface IServicioAuth
{
    AuthResponse Login(LoginRequest request);
    void CrearAdminPorDefecto();
}
