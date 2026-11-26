using Microsoft.EntityFrameworkCore;
using TicketSale.Dtos;
using TicketSale.Excepciones;

namespace TicketSale.Middlewares;

// Único lugar donde las excepciones se convierten en respuestas HTTP.
// Los servicios solo lanzan excepciones de negocio; aquí se decide el código de estado.
public class ManejoErroresMiddleware(RequestDelegate siguiente, ILogger<ManejoErroresMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await siguiente(contexto);
        }
        catch (Exception ex)
        {
            // Si la respuesta ya empezó a enviarse no se puede cambiar el código de estado.
            if (contexto.Response.HasStarted)
            {
                throw;
            }

            await ResponderErrorAsync(contexto, ex);
        }
    }

    private async Task ResponderErrorAsync(HttpContext contexto, Exception ex)
    {
        int status;
        string mensaje;

        if (ex is RecursoNoEncontradoException)
        {
            status = 404;
            mensaje = ex.Message;
        }
        else if (ex is ConflictoException)
        {
            status = 409;
            mensaje = ex.Message;
        }
        else if (ex is AutorizacionException)
        {
            status = 401;
            mensaje = ex.Message;
        }
        else if (ex is ArgumentException)
        {
            status = 400;
            mensaje = ex.Message;
        }
        else if (ex is BadHttpRequestException)
        {
            // Cuerpo de la petición ilegible (por ejemplo, un JSON mal escrito).
            status = 400;
            mensaje = "La petición no tiene un formato válido";
        }
        else if (ex is DbUpdateException)
        {
            // La base de datos rechazó el cambio (por ejemplo un dato repetido que debe ser único).
            status = 409;
            mensaje = "No se pudo guardar: los datos entran en conflicto con otros registros";
            logger.LogError(ex, "Error al guardar en la base de datos");
        }
        else
        {
            status = 500;
            mensaje = "Ocurrió un error inesperado. Intente nuevamente.";
            logger.LogError(ex, "Error no controlado");
        }

        ErrorResponse respuesta = new(status, mensaje);
        contexto.Response.StatusCode = status;
        await contexto.Response.WriteAsJsonAsync(respuesta);
    }
}
