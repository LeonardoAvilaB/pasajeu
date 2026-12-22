using Microsoft.Extensions.Logging.Abstractions;
using PasajeU.Server.Carnets;
using PasajeU.Server.Notificaciones;
using PasajeU.Shared.Enums;

namespace PasajeU.Tests;

public class ObservadoresTests
{
    private sealed class Espia : IObservadorCarnet
    {
        public List<EventoCarnet> Recibidos { get; } = [];

        public Task NotificarAsync(EventoCarnet evento, CancellationToken ct)
        {
            Recibidos.Add(evento);
            return Task.CompletedTask;
        }
    }

    private sealed class QueFalla : IObservadorCarnet
    {
        public Task NotificarAsync(EventoCarnet evento, CancellationToken ct) => throw new InvalidOperationException("SMTP caído");
    }

    private static EventoCarnet Evento() =>
        new(Guid.NewGuid(), "PSJ-2026-00042", Guid.NewGuid(), "Bruno", "bruno@udi.bo", TipoNotificacion.CARNET_SUSPENDIDO, EstadoCarnet.ACTIVO, EstadoCarnet.SUSPENDIDO, "GRADUADO", null, DateTime.UtcNow);

    [Fact]
    public async Task Todos_los_observadores_suscritos_reciben_el_evento()
    {
        var a = new Espia();
        var b = new Espia();
        var publicador = new PublicadorEventosCarnet([a, b], NullLogger<PublicadorEventosCarnet>.Instance);

        await publicador.PublicarAsync(Evento());

        Assert.Single(a.Recibidos);
        Assert.Single(b.Recibidos);
    }

    [Fact]
    public async Task Si_un_observador_falla_los_demas_igual_reciben_el_evento()
    {
        var espia = new Espia();
        var publicador = new PublicadorEventosCarnet([new QueFalla(), espia], NullLogger<PublicadorEventosCarnet>.Instance);

        await publicador.PublicarAsync(Evento());

        Assert.Single(espia.Recibidos);
    }

    [Fact]
    public async Task Un_observador_desuscrito_ya_no_recibe_eventos()
    {
        var espia = new Espia();
        var publicador = new PublicadorEventosCarnet([espia], NullLogger<PublicadorEventosCarnet>.Instance);

        publicador.Desuscribir(espia);
        await publicador.PublicarAsync(Evento());

        Assert.Empty(espia.Recibidos);
    }

    [Fact]
    public void Cada_tipo_de_evento_tiene_su_mensaje_para_el_estudiante()
    {
        foreach (var tipo in Enum.GetValues<TipoNotificacion>())
        {
            var (titulo, mensaje) = MensajesCarnet.Para(Evento() with { Tipo = tipo });
            Assert.False(string.IsNullOrWhiteSpace(titulo));
            Assert.Contains("PSJ-2026-00042", mensaje);
        }
    }
}
