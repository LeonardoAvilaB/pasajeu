namespace PasajeU.Server.UniConnect;

public enum OrigenDato
{
    UNICONNECT,
    CACHE,
    ULTIMO_CONOCIDO
}

public record InfoAcademica(
    string Universidad,
    string CodRegistro,
    string Documento,
    string NombreCompleto,
    string Carrera,
    int Semestre,
    string Email,
    string Estado,
    DateTime ConsultadoEn,
    OrigenDato Origen = OrigenDato.UNICONNECT)
{
    public bool Activo => Estado == "ACTIVO";
}

public interface IServicioAcademico
{
    Task<InfoAcademica?> ConsultarAsync(string universidad, string codRegistro, CancellationToken ct = default);
    void Olvidar(string universidad, string codRegistro);
}
