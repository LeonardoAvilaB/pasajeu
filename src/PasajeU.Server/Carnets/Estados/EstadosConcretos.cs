using PasajeU.Server.Entidades;
using PasajeU.Shared.Enums;

namespace PasajeU.Server.Carnets.Estados;

public sealed class EstadoSolicitado : EstadoCarnetBase
{
    public override EstadoCarnet Estado => EstadoCarnet.SOLICITADO;

    public override void Aprobar(Carnet carnet, DateTime ahora, int mesesVigencia)
    {
        carnet.Estado = EstadoCarnet.ACTIVO;
        carnet.Motivo = null;
        carnet.EmitidoEn = ahora;
        carnet.VenceEn = ahora.AddMonths(mesesVigencia);
        carnet.VersionQr++;
    }

    public override void Rechazar(Carnet carnet, string motivo)
    {
        carnet.Estado = EstadoCarnet.RECHAZADO;
        carnet.Motivo = motivo;
    }
}

public sealed class EstadoActivo : EstadoCarnetBase
{
    public override EstadoCarnet Estado => EstadoCarnet.ACTIVO;
    public override bool PermiteValidar => true;
    public override bool PermiteQr => true;

    public override void Suspender(Carnet carnet, string motivo, bool automatica)
    {
        carnet.Estado = EstadoCarnet.SUSPENDIDO;
        carnet.Motivo = motivo;
        carnet.SuspensionAutomatica = automatica;
    }

    public override void Vencer(Carnet carnet)
    {
        carnet.Estado = EstadoCarnet.VENCIDO;
        carnet.Motivo = "Terminó el periodo de vigencia";
    }
}

public sealed class EstadoSuspendido : EstadoCarnetBase
{
    public override EstadoCarnet Estado => EstadoCarnet.SUSPENDIDO;

    public override void Reactivar(Carnet carnet)
    {
        carnet.Estado = EstadoCarnet.ACTIVO;
        carnet.Motivo = null;
        carnet.SuspensionAutomatica = false;
        carnet.VersionQr++;
    }

    public override void Vencer(Carnet carnet)
    {
        carnet.Estado = EstadoCarnet.VENCIDO;
        carnet.Motivo = "Terminó el periodo de vigencia";
        carnet.SuspensionAutomatica = false;
    }
}

public sealed class EstadoVencido : EstadoCarnetBase
{
    public override EstadoCarnet Estado => EstadoCarnet.VENCIDO;
    public override bool EsFinal => true;
}

public sealed class EstadoRechazado : EstadoCarnetBase
{
    public override EstadoCarnet Estado => EstadoCarnet.RECHAZADO;
    public override bool EsFinal => true;
}

public static class EstadosCarnet
{
    private static readonly Dictionary<EstadoCarnet, EstadoCarnetBase> Instancias = new()
    {
        [EstadoCarnet.SOLICITADO] = new EstadoSolicitado(),
        [EstadoCarnet.ACTIVO] = new EstadoActivo(),
        [EstadoCarnet.SUSPENDIDO] = new EstadoSuspendido(),
        [EstadoCarnet.VENCIDO] = new EstadoVencido(),
        [EstadoCarnet.RECHAZADO] = new EstadoRechazado()
    };

    public static EstadoCarnetBase Para(EstadoCarnet estado) => Instancias[estado];
}
