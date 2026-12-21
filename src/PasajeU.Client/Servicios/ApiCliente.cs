using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using PasajeU.Shared.Dtos;
using PasajeU.Shared.Enums;

namespace PasajeU.Client.Servicios;

public class ApiCliente(HttpClient http, SesionService sesion, NavigationManager navegacion)
{
    public Task<SesionDto> LoginAsync(LoginDto dto) => EnviarAsync<SesionDto>(HttpMethod.Post, "api/auth/login", dto);

    public Task<OpcionesRegistroDto> IniciarRegistroAsync(string documento) =>
        EnviarAsync<OpcionesRegistroDto>(HttpMethod.Post, "api/registro/iniciar", new IniciarRegistroDto(documento));

    public Task<CodigoEnviadoDto> SolicitarCodigoAsync(string documento, string universidad) =>
        EnviarAsync<CodigoEnviadoDto>(HttpMethod.Post, "api/registro/codigo", new SolicitarCodigoDto(documento, universidad));

    public Task<SesionDto> ConfirmarRegistroAsync(ConfirmarRegistroDto dto) =>
        EnviarAsync<SesionDto>(HttpMethod.Post, "api/registro/confirmar", dto);

    public Task<CarnetDto?> MiCarnetAsync() => EnviarOpcionalAsync<CarnetDto>(HttpMethod.Get, "api/carnets/mio");

    public Task<CarnetDto> SolicitarCarnetAsync(SolicitarCarnetDto dto) => EnviarAsync<CarnetDto>(HttpMethod.Post, "api/carnets/solicitud", dto);

    public Task<QrCarnetDto> MiQrAsync() => EnviarAsync<QrCarnetDto>(HttpMethod.Get, "api/carnets/mio/qr");

    public Task<List<NotificacionDto>> NotificacionesAsync() => EnviarAsync<List<NotificacionDto>>(HttpMethod.Get, "api/notificaciones");

    public Task<int> NoLeidasAsync() => EnviarAsync<int>(HttpMethod.Get, "api/notificaciones/no-leidas");

    public Task MarcarLeidaAsync(Guid id) => EnviarAsync(HttpMethod.Post, $"api/notificaciones/{id}/leida");

    public Task LeerTodasAsync() => EnviarAsync(HttpMethod.Post, "api/notificaciones/leer-todas");

    public Task<ResultadoValidacionDto> ValidarAsync(string token) =>
        EnviarAsync<ResultadoValidacionDto>(HttpMethod.Post, "api/validaciones", new ValidarQrDto(token));

    public Task<List<ValidacionDto>> MisValidacionesAsync() => EnviarAsync<List<ValidacionDto>>(HttpMethod.Get, "api/validaciones/mias?limite=15");

    public Task<List<ValidacionDto>> ValidacionesRecientesAsync() => EnviarAsync<List<ValidacionDto>>(HttpMethod.Get, "api/validaciones?limite=12");

    public Task<PaginaDto<CarnetResumenDto>> CarnetsAsync(EstadoCarnet? estado, string? universidad, string? buscar, int pagina)
    {
        var parametros = new List<string> { $"pagina={pagina}", "tamano=15" };
        if (estado is not null) parametros.Add($"estado={estado}");
        if (!string.IsNullOrWhiteSpace(universidad)) parametros.Add($"universidad={Uri.EscapeDataString(universidad)}");
        if (!string.IsNullOrWhiteSpace(buscar)) parametros.Add($"buscar={Uri.EscapeDataString(buscar)}");
        return EnviarAsync<PaginaDto<CarnetResumenDto>>(HttpMethod.Get, "api/carnets?" + string.Join('&', parametros));
    }

    public Task<CarnetDto> CarnetAsync(Guid id) => EnviarAsync<CarnetDto>(HttpMethod.Get, $"api/carnets/{id}");

    public Task<List<ValidacionDto>> ValidacionesDeCarnetAsync(Guid id) => EnviarAsync<List<ValidacionDto>>(HttpMethod.Get, $"api/carnets/{id}/validaciones");

    public Task<CarnetDto> AprobarAsync(Guid id) => EnviarAsync<CarnetDto>(HttpMethod.Post, $"api/carnets/{id}/aprobar");

    public Task<CarnetDto> RechazarAsync(Guid id, string motivo) => EnviarAsync<CarnetDto>(HttpMethod.Post, $"api/carnets/{id}/rechazar", new MotivoDto(motivo));

    public Task<CarnetDto> SuspenderAsync(Guid id, string motivo) => EnviarAsync<CarnetDto>(HttpMethod.Post, $"api/carnets/{id}/suspender", new MotivoDto(motivo));

    public Task<CarnetDto> ReactivarAsync(Guid id) => EnviarAsync<CarnetDto>(HttpMethod.Post, $"api/carnets/{id}/reactivar");

    public Task<ResumenDto> ResumenAsync() => EnviarAsync<ResumenDto>(HttpMethod.Get, "api/reportes/resumen");

    public Task<List<EstadoUniversidadDto>> UniversidadesAsync() => EnviarAsync<List<EstadoUniversidadDto>>(HttpMethod.Get, "api/admin/universidades");

    public Task<ResultadoRevalidacionDto> RevalidarAsync() => EnviarAsync<ResultadoRevalidacionDto>(HttpMethod.Post, "api/admin/revalidar");

    public Task<ResultadoRevalidacionDto?> UltimaRevalidacionAsync() => EnviarOpcionalAsync<ResultadoRevalidacionDto>(HttpMethod.Get, "api/admin/revalidacion");

    public Task<List<ValidadorDto>> ValidadoresAsync() => EnviarAsync<List<ValidadorDto>>(HttpMethod.Get, "api/validadores");

    public Task<ValidadorDto> CrearValidadorAsync(CrearValidadorDto dto) => EnviarAsync<ValidadorDto>(HttpMethod.Post, "api/validadores", dto);

    public Task CambiarValidadorAsync(Guid id, bool activo) =>
        EnviarAsync(HttpMethod.Post, $"api/validadores/{id}/{(activo ? "activar" : "desactivar")}");

    private async Task<T> EnviarAsync<T>(HttpMethod metodo, string ruta, object? cuerpo = null)
    {
        using var respuesta = await SolicitarAsync(metodo, ruta, cuerpo);
        return (await respuesta.Content.ReadFromJsonAsync<T>())!;
    }

    private async Task<T?> EnviarOpcionalAsync<T>(HttpMethod metodo, string ruta) where T : class
    {
        using var respuesta = await SolicitarAsync(metodo, ruta, null);
        if (respuesta.StatusCode == HttpStatusCode.NoContent)
        {
            return null;
        }
        return await respuesta.Content.ReadFromJsonAsync<T>();
    }

    private async Task EnviarAsync(HttpMethod metodo, string ruta, object? cuerpo = null)
    {
        using var respuesta = await SolicitarAsync(metodo, ruta, cuerpo);
    }

    private async Task<HttpResponseMessage> SolicitarAsync(HttpMethod metodo, string ruta, object? cuerpo)
    {
        await sesion.CargarAsync();
        var solicitud = new HttpRequestMessage(metodo, ruta);
        if (sesion.Token is not null)
        {
            solicitud.Headers.Authorization = new AuthenticationHeaderValue("Bearer", sesion.Token);
        }
        if (cuerpo is not null)
        {
            solicitud.Content = JsonContent.Create(cuerpo, cuerpo.GetType());
        }

        HttpResponseMessage respuesta;
        try
        {
            respuesta = await http.SendAsync(solicitud);
        }
        catch (HttpRequestException)
        {
            throw new ApiException(0, "No hay conexión con el servidor de PasajeU");
        }

        if (respuesta.IsSuccessStatusCode)
        {
            return respuesta;
        }

        var mensaje = await LeerMensajeAsync(respuesta);
        var codigo = (int)respuesta.StatusCode;
        respuesta.Dispose();

        if (codigo == 401 && sesion.Token is not null)
        {
            await sesion.CerrarAsync();
            navegacion.NavigateTo("login?expirada=1");
        }
        throw new ApiException(codigo, mensaje);
    }

    private static async Task<string> LeerMensajeAsync(HttpResponseMessage respuesta)
    {
        try
        {
            using var documento = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
            if (documento.RootElement.TryGetProperty("message", out var mensaje) && mensaje.GetString() is { Length: > 0 } texto)
            {
                return texto;
            }
            if (documento.RootElement.TryGetProperty("title", out var titulo) && titulo.GetString() is { Length: > 0 } t)
            {
                return t;
            }
        }
        catch (JsonException)
        {
        }
        return respuesta.StatusCode switch
        {
            HttpStatusCode.Forbidden => "No tienes permiso para esta acción",
            HttpStatusCode.NotFound => "No se encontró el recurso solicitado",
            _ => $"Error {(int)respuesta.StatusCode} del servidor"
        };
    }
}
