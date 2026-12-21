using System.Text.Json;
using Microsoft.JSInterop;
using PasajeU.Shared.Dtos;

namespace PasajeU.Client.Servicios;

public class SesionService(IJSRuntime js)
{
    private const string Clave = "pasajeu.sesion";
    private bool cargada;

    public SesionGuardada? Actual { get; private set; }
    public UsuarioDto? Usuario => Vigente ? Actual!.Usuario : null;
    public string? Token => Vigente ? Actual!.Token : null;
    public bool Vigente => Actual is not null && Actual.ExpiraEn > DateTime.UtcNow;

    public event Action? Cambio;

    public async Task CargarAsync()
    {
        if (cargada)
        {
            return;
        }
        cargada = true;

        var texto = await js.InvokeAsync<string?>("pasajeu.leer", Clave);
        if (string.IsNullOrEmpty(texto))
        {
            return;
        }

        try
        {
            Actual = JsonSerializer.Deserialize<SesionGuardada>(texto);
        }
        catch (JsonException)
        {
            Actual = null;
        }

        if (!Vigente)
        {
            await CerrarAsync();
        }
    }

    public async Task IniciarAsync(SesionDto sesion)
    {
        Actual = new SesionGuardada(sesion.AccessToken, DateTime.UtcNow.AddSeconds(sesion.ExpiresIn - 30), sesion.Usuario);
        await js.InvokeVoidAsync("pasajeu.guardar", Clave, JsonSerializer.Serialize(Actual));
        Cambio?.Invoke();
    }

    public async Task CerrarAsync()
    {
        Actual = null;
        await js.InvokeVoidAsync("pasajeu.borrar", Clave);
        Cambio?.Invoke();
    }
}

public record SesionGuardada(string Token, DateTime ExpiraEn, UsuarioDto Usuario);
