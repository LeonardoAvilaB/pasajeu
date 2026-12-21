namespace PasajeU.Server.Validaciones.Cadena;

public abstract class ManejadorValidacion
{
    private ManejadorValidacion? siguiente;

    public ManejadorValidacion Enlazar(ManejadorValidacion manejador)
    {
        siguiente = manejador;
        return manejador;
    }

    public async Task ManejarAsync(ContextoValidacion contexto, CancellationToken ct)
    {
        await ProcesarAsync(contexto, ct);
        if (!contexto.Rechazado && siguiente is not null)
        {
            await siguiente.ManejarAsync(contexto, ct);
        }
    }

    protected abstract Task ProcesarAsync(ContextoValidacion contexto, CancellationToken ct);
}
