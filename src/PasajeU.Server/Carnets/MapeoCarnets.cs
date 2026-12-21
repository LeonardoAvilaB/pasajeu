using PasajeU.Server.Entidades;
using PasajeU.Shared.Dtos;

namespace PasajeU.Server.Carnets;

public static class MapeoCarnets
{
    public static CarnetDto ADto(Carnet c, int validacionesHoy) => new(
        c.Id,
        c.Numero,
        c.Estado,
        c.Motivo,
        c.Estudiante.NombreCompleto,
        c.Estudiante.Documento,
        c.Estudiante.Universidad,
        c.Estudiante.CodRegistro,
        c.Estudiante.Carrera,
        c.Estudiante.Semestre,
        c.Estudiante.EstadoAcademico,
        c.Estudiante.UltimaVerificacion,
        c.SolicitadoEn,
        c.EmitidoEn,
        c.VenceEn,
        c.FotoDataUrl,
        validacionesHoy,
        c.Historial
            .OrderByDescending(h => h.Fecha)
            .Select(h => new HistorialCarnetDto(h.De, h.A, h.Motivo, h.Actor, h.Fecha))
            .ToList());

    public static CarnetResumenDto AResumen(Carnet c) => new(
        c.Id,
        c.Numero,
        c.Estado,
        c.Estudiante.NombreCompleto,
        c.Estudiante.Documento,
        c.Estudiante.Universidad,
        c.Estudiante.Carrera,
        c.SolicitadoEn,
        c.VenceEn,
        c.Motivo);

    public static void ActualizarDesde(this Estudiante estudiante, UniConnect.InfoAcademica info)
    {
        if (info.Origen == UniConnect.OrigenDato.ULTIMO_CONOCIDO)
        {
            return;
        }
        estudiante.NombreCompleto = info.NombreCompleto;
        estudiante.Carrera = info.Carrera;
        estudiante.Semestre = info.Semestre;
        estudiante.EstadoAcademico = info.Estado;
        estudiante.UltimaVerificacion = info.ConsultadoEn;
    }
}
