namespace PasajeU.Server.Comun;

public class ExcepcionAplicacion(int codigo, string mensaje) : Exception(mensaje)
{
    public int Codigo { get; } = codigo;
}

public class ReglaNegocioException(string mensaje, int codigo = StatusCodes.Status400BadRequest)
    : ExcepcionAplicacion(codigo, mensaje);

public class ConflictoException(string mensaje) : ExcepcionAplicacion(StatusCodes.Status409Conflict, mensaje);

public class NoEncontradoException(string mensaje) : ExcepcionAplicacion(StatusCodes.Status404NotFound, mensaje);

public class NoAutorizadoException(string mensaje) : ExcepcionAplicacion(StatusCodes.Status401Unauthorized, mensaje);

public class ProhibidoException(string mensaje) : ExcepcionAplicacion(StatusCodes.Status403Forbidden, mensaje);
