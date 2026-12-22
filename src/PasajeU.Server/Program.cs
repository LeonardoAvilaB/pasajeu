using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using PasajeU.Server.Autenticacion;
using PasajeU.Server.Carnets;
using PasajeU.Server.Comun;
using PasajeU.Server.Configuracion;
using PasajeU.Server.Correo;
using PasajeU.Server.Datos;
using PasajeU.Server.Notificaciones;
using PasajeU.Server.Registro;
using PasajeU.Server.Revalidacion;
using PasajeU.Server.Semilla;
using PasajeU.Server.UniConnect;
using PasajeU.Server.Validaciones;
using PasajeU.Server.Validaciones.Cadena;

var archivoEnv = CargadorEnv.Cargar();
var builder = WebApplication.CreateBuilder(args);
var opciones = OpcionesPasajeU.Desde(builder.Configuration);

builder.Services.AddSingleton(opciones);
builder.Services.AddDbContext<PasajeUDbContext>(o => o.UseNpgsql(opciones.CadenaConexion));
builder.Services.AddMemoryCache();
builder.Services.AddExceptionHandler<ManejadorErrores>();
builder.Services.AddProblemDetails();

builder.Services.AddSingleton<SesionUniConnect>();
builder.Services.AddHttpClient<UniConnectClient>();
builder.Services.AddScoped<ServicioAcademicoUniConnect>();
builder.Services.AddScoped<IServicioAcademico>(sp => new ServicioAcademicoConCache(
    sp.GetRequiredService<ServicioAcademicoUniConnect>(),
    sp.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>(),
    opciones,
    sp.GetRequiredService<ILogger<ServicioAcademicoConCache>>()));

builder.Services.AddSingleton<IEnvioCorreo, CorreoConsola>();
builder.Services.AddSingleton<ServicioTokens>();
builder.Services.AddSingleton<ServicioQr>();
builder.Services.AddScoped<RegistroService>();

builder.Services.AddSingleton<MaquinaEstadosCarnet>();
builder.Services.AddScoped<CarnetsService>();

builder.Services.AddScoped<IObservadorCarnet, NotificacionEnAppObservador>();
builder.Services.AddScoped<IObservadorCarnet, CorreoEstudianteObservador>();
builder.Services.AddScoped<IObservadorCarnet, BitacoraObservador>();
builder.Services.AddScoped<PublicadorEventosCarnet>();

builder.Services.AddScoped<FirmaQrManejador>();
builder.Services.AddScoped<QrVigenteManejador>();
builder.Services.AddScoped<CarnetExistenteManejador>();
builder.Services.AddScoped<VigenciaCarnetManejador>();
builder.Services.AddScoped<EstadoCarnetManejador>();
builder.Services.AddScoped<InscripcionActivaManejador>();
builder.Services.AddScoped<LimiteUsosManejador>();
builder.Services.AddScoped<CadenaValidacion>();
builder.Services.AddScoped<ValidacionesService>();

builder.Services.AddSingleton<EstadoRevalidacion>();
builder.Services.AddScoped<ServicioRevalidacion>();
builder.Services.AddScoped<SemillaDemo>();

var modoSemilla = args.Contains("--semilla-demo");
if (!modoSemilla)
{
    builder.Services.AddHostedService<RevalidacionPeriodica>();
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = ServicioTokens.Emisor,
            ValidAudience = ServicioTokens.Emisor,
            IssuerSigningKey = ServicioTokens.Clave(opciones.JwtSecret),
            NameClaimType = "name",
            RoleClaimType = "role",
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PasajeU API",
        Version = "v1",
        Description = "Carnet de pasaje estudiantil validado con UniConnect SCZ"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Pega el accessToken de /api/auth/login"
    });
    c.AddSecurityRequirement(documento => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", documento)] = []
    });
});

var app = builder.Build();

if (archivoEnv is not null)
{
    app.Logger.LogInformation("Configuración cargada desde {Archivo}", archivoEnv);
}

await SemillaInicial.EjecutarAsync(app.Services);

if (modoSemilla)
{
    using var alcance = app.Services.CreateScope();
    await alcance.ServiceProvider.GetRequiredService<SemillaDemo>().EjecutarAsync();
    return;
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PasajeU API v1");
    c.DocumentTitle = "PasajeU API";
});

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/health", async (PasajeUDbContext db) => Results.Ok(new
{
    status = "ok",
    servicio = "PasajeU",
    baseDatos = await db.Database.CanConnectAsync() ? "conectada" : "sin conexión",
    fecha = DateTime.UtcNow
})).AllowAnonymous();

app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();
