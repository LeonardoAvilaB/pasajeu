using PasajeU.Server.Carnets;

namespace PasajeU.Server.Notificaciones;

public class PublicadorEventosCarnet
{
    private readonly List<IObservadorCarnet> observadores = [];
    private readonly ILogger<PublicadorEventosCarnet> logger;

    public PublicadorEventosCarnet(IEnumerable<IObservadorCarnet> iniciales, ILogger<PublicadorEventosCarnet> logger)
    {
        this.logger = logger;
        foreach (var observador in iniciales)
        {
            Suscribir(observador);
        }
    }

    public void Suscribir(IObservadorCarnet observador)
    {
        if (!observadores.Contains(observador))
        {
            observadores.Add(observador);
        }
    }

    public void Desuscribir(IObservadorCarnet observador) => observadores.Remove(observador);

    public async Task PublicarAsync(IEnumerable<EventoCarnet> eventos, CancellationToken ct = default)
    {
        foreach (var evento in eventos)
        {
            foreach (var observador in observadores)
            {
                try
                {
                    await observador.NotificarAsync(evento, ct);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "El observador {Observador} falló con el evento {Tipo}", observador.GetType().Name, evento.Tipo);
                }
            }
        }
    }

    public Task PublicarAsync(EventoCarnet evento, CancellationToken ct = default) => PublicarAsync([evento], ct);
}
