using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using PasajeU.Server.Configuracion;

namespace PasajeU.Server.UniConnect;

public class UniConnectClient(HttpClient http, SesionUniConnect sesion, OpcionesPasajeU opciones, ILogger<UniConnectClient> logger)
{
    public async Task<List<EstadoUniversidad>> EstadoUniversidadesAsync(CancellationToken ct = default)
    {
        return await ObtenerAsync<List<EstadoUniversidad>>("/universidades", ct) ?? [];
    }

    public async Task<BusquedaDocumento> BuscarPorDocumentoAsync(string documento, CancellationToken ct = default)
    {
        var resultado = await ObtenerAsync<BusquedaDocumento>($"/estudiantes/documento/{Uri.EscapeDataString(documento)}", ct);
        return resultado ?? new BusquedaDocumento(documento, 0, [], []);
    }

    public Task<AcademicRecord?> BuscarPorCodigoAsync(string universidad, string codigo, CancellationToken ct = default)
    {
        return ObtenerAsync<AcademicRecord>($"/estudiantes/{Uri.EscapeDataString(universidad)}/{Uri.EscapeDataString(codigo)}", ct);
    }

    private async Task<T?> ObtenerAsync<T>(string ruta, CancellationToken ct, bool reintentar = true)
    {
        var token = await ObtenerTokenAsync(ct);
        using var solicitud = new HttpRequestMessage(HttpMethod.Get, opciones.UniConnectUrl + ruta);
        solicitud.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        solicitud.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        using var respuesta = await EnviarAsync(solicitud, ct);

        if (respuesta.StatusCode == HttpStatusCode.Unauthorized && reintentar)
        {
            sesion.Invalidar();
            return await ObtenerAsync<T>(ruta, ct, false);
        }
        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            return default;
        }
        if (respuesta.StatusCode == HttpStatusCode.ServiceUnavailable)
        {
            throw new UniConnectNoDisponibleException("UniConnect no pudo consultar a ninguna universidad en este momento");
        }
        if (respuesta.StatusCode == HttpStatusCode.TooManyRequests)
        {
            throw new UniConnectNoDisponibleException("UniConnect está limitando las consultas, intente en unos segundos");
        }
        if (!respuesta.IsSuccessStatusCode)
        {
            throw new UniConnectErrorException($"UniConnect respondió {(int)respuesta.StatusCode}: {await MensajeAsync(respuesta, ct)}");
        }

        return await respuesta.Content.ReadFromJsonAsync<T>(ct);
    }

    private async Task<string> ObtenerTokenAsync(CancellationToken ct)
    {
        if (sesion.Vigente)
        {
            return sesion.Token!;
        }

        await sesion.Candado.WaitAsync(ct);
        try
        {
            if (sesion.Vigente)
            {
                return sesion.Token!;
            }

            using var solicitud = new HttpRequestMessage(HttpMethod.Post, opciones.UniConnectUrl + "/auth/login")
            {
                Content = JsonContent.Create(new { email = opciones.UniConnectEmail, password = opciones.UniConnectPassword })
            };
            using var respuesta = await EnviarAsync(solicitud, ct);

            if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
            {
                throw new UniConnectErrorException("UniConnect rechazó las credenciales de sistema de PasajeU");
            }
            if (respuesta.StatusCode == HttpStatusCode.TooManyRequests)
            {
                throw new UniConnectNoDisponibleException("El gateway de UniConnect bloqueó temporalmente el inicio de sesión (429)");
            }
            if (!respuesta.IsSuccessStatusCode)
            {
                throw new UniConnectErrorException($"No se pudo iniciar sesión en UniConnect ({(int)respuesta.StatusCode}): {await MensajeAsync(respuesta, ct)}");
            }

            var datos = await respuesta.Content.ReadFromJsonAsync<RespuestaLogin>(ct)
                        ?? throw new UniConnectErrorException("UniConnect devolvió una respuesta de login vacía");
            sesion.Guardar(datos.AccessToken, datos.ExpiresIn);
            logger.LogInformation("Sesión de sistema iniciada en UniConnect");
            return datos.AccessToken;
        }
        finally
        {
            sesion.Candado.Release();
        }
    }

    private async Task<HttpResponseMessage> EnviarAsync(HttpRequestMessage solicitud, CancellationToken ct)
    {
        try
        {
            using var limite = CancellationTokenSource.CreateLinkedTokenSource(ct);
            limite.CancelAfter(opciones.UniConnectTimeoutMs);
            return await http.SendAsync(solicitud, limite.Token);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !ct.IsCancellationRequested)
        {
            throw new UniConnectNoDisponibleException("No se pudo conectar con UniConnect. Verifique que el gateway esté en ejecución");
        }
    }

    private static async Task<string> MensajeAsync(HttpResponseMessage respuesta, CancellationToken ct)
    {
        try
        {
            using var documento = await JsonDocument.ParseAsync(await respuesta.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
            if (documento.RootElement.TryGetProperty("message", out var mensaje))
            {
                return mensaje.ValueKind == JsonValueKind.Array
                    ? string.Join(". ", mensaje.EnumerateArray().Select(m => m.GetString()))
                    : mensaje.GetString() ?? "sin detalle";
            }
        }
        catch (JsonException)
        {
        }
        return "sin detalle";
    }
}
