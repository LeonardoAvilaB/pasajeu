namespace PasajeU.Server.UniConnect;

public class ServicioAcademicoUniConnect(UniConnectClient cliente) : IServicioAcademico
{
    public async Task<InfoAcademica?> ConsultarAsync(string universidad, string codRegistro, CancellationToken ct = default)
    {
        var registro = await cliente.BuscarPorCodigoAsync(universidad, codRegistro, ct);
        return registro is null ? null : Convertir(registro);
    }

    public void Olvidar(string universidad, string codRegistro)
    {
    }

    public static InfoAcademica Convertir(AcademicRecord r) => new(
        r.Universidad, r.CodRegistro, r.Documento, r.NombreCompleto, r.Carrera, r.Semestre, r.Email, r.Estado, DateTime.UtcNow);
}
