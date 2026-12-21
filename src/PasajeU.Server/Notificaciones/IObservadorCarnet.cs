using PasajeU.Server.Carnets;

namespace PasajeU.Server.Notificaciones;

public interface IObservadorCarnet
{
    Task NotificarAsync(EventoCarnet evento, CancellationToken ct);
}
