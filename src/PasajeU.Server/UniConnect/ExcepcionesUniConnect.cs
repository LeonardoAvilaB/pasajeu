using PasajeU.Server.Comun;

namespace PasajeU.Server.UniConnect;

public class UniConnectNoDisponibleException(string mensaje)
    : ExcepcionAplicacion(StatusCodes.Status503ServiceUnavailable, mensaje);

public class UniConnectErrorException(string mensaje)
    : ExcepcionAplicacion(StatusCodes.Status502BadGateway, mensaje);
