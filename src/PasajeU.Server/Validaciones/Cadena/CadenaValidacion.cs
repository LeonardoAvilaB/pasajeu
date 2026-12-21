namespace PasajeU.Server.Validaciones.Cadena;

public class CadenaValidacion(
    FirmaQrManejador firma,
    QrVigenteManejador qrVigente,
    CarnetExistenteManejador carnetExistente,
    VigenciaCarnetManejador vigencia,
    EstadoCarnetManejador estado,
    InscripcionActivaManejador inscripcion,
    LimiteUsosManejador limite)
{
    public ManejadorValidacion Construir()
    {
        firma.Enlazar(qrVigente)
            .Enlazar(carnetExistente)
            .Enlazar(vigencia)
            .Enlazar(estado)
            .Enlazar(inscripcion)
            .Enlazar(limite);
        return firma;
    }
}
