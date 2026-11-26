using TicketSale.Data;
using TicketSale.Dtos;
using TicketSale.Excepciones;
using TicketSale.Modelos;
using TicketSale.Repositorios;

namespace TicketSale.Servicios;

public class ServicioClientes(IRepositorioClientes repositorio, IUnitOfWork unidadDeTrabajo) : IServicioClientes
{
    public Cliente Registrar(CrearClienteRequest request)
    {
        string correo = request.Correo.Trim().ToLower();
        string password = request.Password.Trim();

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("La contraseña es obligatoria");
        }

        if (repositorio.BuscarPorCorreo(correo) != null)
        {
            throw new ConflictoException($"Ya existe un cliente con el correo {correo}");
        }

        Cliente nuevo = new()
        {
            Nombre = request.Nombre.Trim(),
            Correo = correo,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Rol = "Cliente",
            Activo = true
        };
        repositorio.Agregar(nuevo);
        unidadDeTrabajo.SaveChanges();
        return nuevo;
    }

    public Cliente BuscarPorId(string id)
    {
        Cliente? cliente = repositorio.BuscarPorId(id) ?? throw new RecursoNoEncontradoException("No existe el cliente indicado");
        return cliente;
    }

    public ResultadoPaginado<Cliente> ListarClientes(int pagina, int tamanoPagina)
    {
        return repositorio.ListarClientes(pagina, tamanoPagina);
    }

    public Cliente Actualizar(string id, ActualizarClienteRequest request)
    {
        Cliente cliente = BuscarPorId(id);
        string correo = request.Correo.Trim().ToLowerInvariant();
        Cliente? existente = repositorio.BuscarPorCorreo(correo);
        if (existente != null && existente.Id != id)
        {
            throw new ConflictoException($"Ya existe un cliente con el correo {correo}");
        }

        cliente.Nombre = request.Nombre.Trim();
        cliente.Correo = correo;
        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            cliente.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password.Trim());
        }

        unidadDeTrabajo.SaveChanges();
        return cliente;
    }

    public Cliente? BuscarPorCorreo(string correo)
    {
        return repositorio.BuscarPorCorreo(correo.Trim().ToLower());
    }

    public void CrearAdminPorDefecto(string nombre, string correo, string password)
    {
        string correoNormalizado = correo.Trim().ToLower();
        if (repositorio.BuscarPorCorreo(correoNormalizado) != null)
        {
            return;
        }

        Cliente admin = new()
        {
            Nombre = nombre.Trim(),
            Correo = correoNormalizado,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Rol = "Administrador",
            Activo = true
        };

        repositorio.Agregar(admin);
        unidadDeTrabajo.SaveChanges();
    }
}
