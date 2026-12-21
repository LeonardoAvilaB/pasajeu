using PasajeU.Server.Configuracion;

namespace PasajeU.Server.Revalidacion;

public class RevalidacionPeriodica(IServiceScopeFactory fabrica, OpcionesPasajeU opciones, ILogger<RevalidacionPeriodica> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken detener)
    {
        try
        {
            using var temporizador = new PeriodicTimer(TimeSpan.FromMinutes(opciones.RevalidacionMinutos));
            while (await temporizador.WaitForNextTickAsync(detener))
            {
                try
                {
                    using var alcance = fabrica.CreateScope();
                    await alcance.ServiceProvider.GetRequiredService<ServicioRevalidacion>().EjecutarAsync(detener);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogError(ex, "La revalidación automática falló");
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
    }
}
