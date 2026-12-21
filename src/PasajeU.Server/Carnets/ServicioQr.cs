using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using PasajeU.Server.Configuracion;
using PasajeU.Server.Entidades;
using QRCoder;

namespace PasajeU.Server.Carnets;

public record TokenQr(Guid CarnetId, int Version, DateTime ExpiraEn);

public class ServicioQr(OpcionesPasajeU opciones)
{
    private const string Prefijo = "PSJ1";

    public (string Token, DateTime ExpiraEn) Generar(Carnet carnet)
    {
        var expira = DateTime.UtcNow.AddSeconds(opciones.QrVigenciaSegundos);
        var cuerpo = $"{Prefijo}.{Base64UrlEncoder.Encode(carnet.Id.ToByteArray())}.{carnet.VersionQr}.{new DateTimeOffset(expira).ToUnixTimeSeconds()}";
        return ($"{cuerpo}.{Firmar(cuerpo)}", expira);
    }

    public TokenQr? Leer(string? token)
    {
        var partes = (token ?? "").Trim().Split('.');
        if (partes.Length != 5 || partes[0] != Prefijo)
        {
            return null;
        }

        var cuerpo = string.Join('.', partes[..4]);
        var esperada = Encoding.ASCII.GetBytes(Firmar(cuerpo));
        if (!CryptographicOperations.FixedTimeEquals(esperada, Encoding.ASCII.GetBytes(partes[4])))
        {
            return null;
        }

        try
        {
            var id = new Guid(Base64UrlEncoder.DecodeBytes(partes[1]));
            var version = int.Parse(partes[2]);
            var expira = DateTimeOffset.FromUnixTimeSeconds(long.Parse(partes[3])).UtcDateTime;
            return new TokenQr(id, version, expira);
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException or OverflowException)
        {
            return null;
        }
    }

    public static string ImagenPng(string contenido)
    {
        using var generador = new QRCodeGenerator();
        using var datos = generador.CreateQrCode(contenido, QRCodeGenerator.ECCLevel.Q);
        var png = new PngByteQRCode(datos).GetGraphic(10);
        return $"data:image/png;base64,{Convert.ToBase64String(png)}";
    }

    private string Firmar(string cuerpo)
    {
        var firma = HMACSHA256.HashData(Encoding.UTF8.GetBytes(opciones.QrSecret), Encoding.UTF8.GetBytes(cuerpo));
        return Base64UrlEncoder.Encode(firma[..16]);
    }
}
