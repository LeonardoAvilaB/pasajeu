using System.ComponentModel.DataAnnotations.Schema;
using PasajeU.Server.Carnets.Estados;
using PasajeU.Shared.Enums;

namespace PasajeU.Server.Entidades;

public class Carnet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int Correlativo { get; set; }
    public Guid EstudianteId { get; set; }
    public Estudiante Estudiante { get; set; } = null!;
    public EstadoCarnet Estado { get; set; } = EstadoCarnet.SOLICITADO;
    public string? Motivo { get; set; }
    public bool SuspensionAutomatica { get; set; }
    public int VersionQr { get; set; } = 1;
    public byte[] FotoDatos { get; set; } = [];
    public string FotoTipo { get; set; } = "image/jpeg";
    public DateTime SolicitadoEn { get; set; } = DateTime.UtcNow;
    public DateTime? EmitidoEn { get; set; }
    public DateTime? VenceEn { get; set; }
    public bool AvisoVencimientoEnviado { get; set; }
    public List<HistorialCarnet> Historial { get; set; } = [];

    [NotMapped]
    public string Numero => $"PSJ-{SolicitadoEn.Year}-{Correlativo:D5}";

    [NotMapped]
    public EstadoCarnetBase EstadoActual => EstadosCarnet.Para(Estado);

    [NotMapped]
    public string FotoDataUrl => FotoDatos.Length == 0 ? "" : $"data:{FotoTipo};base64,{Convert.ToBase64String(FotoDatos)}";
}
