using Microsoft.AspNetCore.Diagnostics;

namespace PasajeU.Server.Comun;

public class ManejadorErrores(ILogger<ManejadorErrores> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excepcion, CancellationToken ct)
    {
        int codigo;
        string mensaje;

        if (excepcion is ExcepcionAplicacion propia)
        {
            codigo = propia.Codigo;
            mensaje = propia.Message;
        }
        else
        {
            codigo = StatusCodes.Status500InternalServerError;
            mensaje = "Ocurrió un error inesperado en PasajeU";
            logger.LogError(excepcion, "Error no controlado en {Ruta}", contexto.Request.Path);
        }

        contexto.Response.StatusCode = codigo;
        await contexto.Response.WriteAsJsonAsync(new { statusCode = codigo, message = mensaje }, ct);
        return true;
    }
}
