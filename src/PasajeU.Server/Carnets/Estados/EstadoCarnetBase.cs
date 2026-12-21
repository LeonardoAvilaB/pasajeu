using PasajeU.Server.Comun;
using PasajeU.Server.Entidades;
using PasajeU.Shared.Enums;

namespace PasajeU.Server.Carnets.Estados;

public abstract class EstadoCarnetBase
{
    public abstract EstadoCarnet Estado { get; }
    public virtual bool PermiteValidar => false;
    public virtual bool PermiteQr => false;
    public virtual bool EsFinal => false;

    public virtual void Aprobar(Carnet carnet, DateTime ahora, int mesesVigencia) => NoPermitido("aprobar");
    public virtual void Rechazar(Carnet carnet, string motivo) => NoPermitido("rechazar");
    public virtual void Suspender(Carnet carnet, string motivo, bool automatica) => NoPermitido("suspender");
    public virtual void Reactivar(Carnet carnet) => NoPermitido("reactivar");
    public virtual void Vencer(Carnet carnet) => NoPermitido("dar por vencido");

    protected void NoPermitido(string accion)
    {
        throw new ConflictoException($"No se puede {accion} un carnet en estado {Estado}");
    }
}
