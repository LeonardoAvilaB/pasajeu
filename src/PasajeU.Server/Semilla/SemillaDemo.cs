using Microsoft.EntityFrameworkCore;
using PasajeU.Server.Carnets;
using PasajeU.Server.Comun;
using PasajeU.Server.Configuracion;
using PasajeU.Server.Datos;
using PasajeU.Server.Entidades;
using PasajeU.Server.Notificaciones;
using PasajeU.Server.UniConnect;
using PasajeU.Server.Validaciones;
using PasajeU.Shared.Enums;

namespace PasajeU.Server.Semilla;

public class SemillaDemo(PasajeUDbContext db, UniConnectClient uniConnect, OpcionesPasajeU opciones)
{
    private enum Escenario
    {
        Activo,
        PorVencer,
        Solicitado,
        Rechazado,
        SuspendidoManual,
        SuspendidoAutomatico,
        DesactualizadoEnUniConnect,
        Vencido,
        Renovado
    }

    private static readonly (string Documento, string Universidad, Escenario Escenario)[] Estudiantes =
    [
        ("7194092", "UDI", Escenario.Activo),
        ("9013357", "UDI", Escenario.Activo),
        ("9134550", "UDI", Escenario.Activo),
        ("4312870", "UDI", Escenario.Activo),
        ("8489058", "UDI", Escenario.Activo),
        ("7702148", "UDI", Escenario.Activo),
        ("9356893", "UDI", Escenario.Activo),
        ("8206370", "UDI", Escenario.Activo),
        ("8173249", "UDI", Escenario.Activo),
        ("8779484", "UDI", Escenario.Activo),
        ("7869796", "UPDS", Escenario.Activo),
        ("6179012", "UPDS", Escenario.Activo),
        ("8067673", "UPDS", Escenario.Activo),
        ("9015969", "UPDS", Escenario.Activo),
        ("8462335", "UPDS", Escenario.Activo),
        ("4960980", "UPDS", Escenario.Activo),
        ("7366087", "UPSA", Escenario.Activo),
        ("7064557", "UPSA", Escenario.Activo),
        ("8093182", "UPSA", Escenario.Activo),
        ("5532217", "UPSA", Escenario.Activo),
        ("4683079", "UPSA", Escenario.Activo),
        ("5554281", "UPSA", Escenario.Activo),
        ("9475862", "UPSA", Escenario.Activo),
        ("5183302", "UPSA", Escenario.Activo),
        ("7668130", "UPSA", Escenario.Activo),
        ("5670337", "UPSA", Escenario.Activo),
        ("4121263", "UPSA", Escenario.Activo),
        ("9508932", "UDI", Escenario.PorVencer),
        ("8421587", "UPDS", Escenario.Solicitado),
        ("9328980", "UPSA", Escenario.Solicitado),
        ("8698203", "UDI", Escenario.Solicitado),
        ("8227102", "UPDS", Escenario.Solicitado),
        ("7471784", "UDI", Escenario.Rechazado),
        ("5445454", "UPSA", Escenario.SuspendidoManual),
        ("6352646", "UPDS", Escenario.SuspendidoAutomatico),
        ("7204865", "UPDS", Escenario.DesactualizadoEnUniConnect),
        ("8970761", "UPDS", Escenario.DesactualizadoEnUniConnect),
        ("7622931", "UDI", Escenario.DesactualizadoEnUniConnect),
        ("4143042", "UPDS", Escenario.Vencido),
        ("6735978", "UPSA", Escenario.Activo),
        ("7628373", "UDI", Escenario.Activo),
        ("7871978", "UDI", Escenario.Renovado),
        ("8119370", "UPDS", Escenario.Activo),
        ("8218004", "UDI", Escenario.Activo),
        ("8408284", "UPSA", Escenario.Renovado),
        ("123456789", "", Escenario.Activo),
        ("987654321", "", Escenario.Activo),
        ("456789123", "", Escenario.Activo),
        ("321654987", "", Escenario.Renovado),
        ("654987321", "", Escenario.Activo),
        ("7001001", "", Escenario.Activo),
        ("7001002", "", Escenario.Activo),
        ("7001003", "", Escenario.Activo),
        ("7001004", "", Escenario.Solicitado),
        ("7845123", "", Escenario.Activo),
        ("6532198", "", Escenario.Activo),
        ("9123456", "", Escenario.Activo),
        ("8456712", "", Escenario.Activo),
        ("6987452", "", Escenario.Activo),
        ("9874563", "", Escenario.Activo)
    ];

    private static readonly (string Nombre, string Email, string Linea)[] Validadores =
    [
        ("Juan Carlos Vargas", "chofer.l18@pasajeu.bo", "Línea 18"),
        ("Rosa Mamani Quispe", "chofer.l72@pasajeu.bo", "Línea 72"),
        ("Marco Antonio Suárez", "inspector.l11@pasajeu.bo", "Línea 11"),
        ("Wilfredo Choque Flores", "chofer.l1@pasajeu.bo", "Línea 1"),
        ("Gladys Rojas Arteaga", "chofer.l9@pasajeu.bo", "Línea 9"),
        ("Fernando Justiniano Paz", "chofer.l17@pasajeu.bo", "Línea 17"),
        ("Ana María Cuéllar", "chofer.l35@pasajeu.bo", "Línea 35"),
        ("René Vaca Díez", "chofer.l52@pasajeu.bo", "Línea 52"),
        ("Jhonny Pedraza Ortiz", "chofer.l101@pasajeu.bo", "Línea 101"),
        ("Patricia Salvatierra Roca", "inspectora.l110@pasajeu.bo", "Línea 110")
    ];

    private static readonly (string Nombre, string Email)[] Operadores =
    [
        ("Carla Méndez Soliz", "operadora@pasajeu.bo")
    ];

    private static readonly string[] Colores = ["#0d6efd", "#6610f2", "#d63384", "#fd7e14", "#198754", "#20c997", "#0dcaf0", "#6f42c1"];

    private const int DiasDeHistorial = 30;

    private readonly Random azar = new(2026);
    private readonly DateTime ahora = DateTime.UtcNow;

    public async Task EjecutarAsync(CancellationToken ct = default)
    {
        if (opciones.DemoPassword.Length < 8)
        {
            throw new InvalidOperationException("Define DEMO_PASSWORD en .env (mínimo 8 caracteres) antes de cargar los datos de demostración");
        }

        await db.Database.EnsureCreatedAsync(ct);
        var hash = Contrasenas.Hashear(opciones.DemoPassword);

        var validadores = await CrearValidadoresAsync(hash, ct);
        await CrearOperadoresAsync(hash, ct);
        var (creados, omitidos, errores) = await CrearEstudiantesAsync(hash, ct);
        if (creados > 0)
        {
            await NumerarPorFechaAsync(ct);
        }
        await NotificarPendientesAsync(ct);
        var validaciones = await CrearValidacionesAsync(validadores, ct);

        Console.WriteLine();
        Console.WriteLine("===== Datos de demostración PasajeU =====");
        Console.WriteLine($"Validadores: {validadores.Count} · Operadores de la Secretaría: {Operadores.Length}");
        Console.WriteLine($"Estudiantes con carnet creados: {creados} (ya existían: {omitidos})");
        Console.WriteLine($"Validaciones generadas: {validaciones}");
        foreach (var error in errores)
        {
            Console.WriteLine($"  Aviso: {error}");
        }
        Console.WriteLine("Contraseña de todas las cuentas demo: la de DEMO_PASSWORD");
        Console.WriteLine("=========================================");
    }

    private async Task CrearOperadoresAsync(string hash, CancellationToken ct)
    {
        foreach (var (nombre, email) in Operadores)
        {
            if (!await db.Usuarios.AnyAsync(u => u.Email == email, ct))
            {
                db.Usuarios.Add(new Usuario
                {
                    Nombre = nombre,
                    Email = email,
                    PasswordHash = hash,
                    Rol = Rol.ADMIN,
                    CreadoEn = ahora.AddDays(-120)
                });
            }
        }
        await db.SaveChangesAsync(ct);
    }

    private async Task NumerarPorFechaAsync(CancellationToken ct)
    {
        await db.Database.ExecuteSqlRawAsync("""
            UPDATE carnets SET "Correlativo" = "Correlativo" + 1000000;
            WITH orden AS (SELECT "Id", ROW_NUMBER() OVER (ORDER BY "SolicitadoEn") AS n FROM carnets)
            UPDATE carnets c SET "Correlativo" = orden.n FROM orden WHERE c."Id" = orden."Id";
            SELECT setval('correlativo_carnet', (SELECT COALESCE(MAX("Correlativo"), 0) + 1 FROM carnets), false);
            """, ct);
        db.ChangeTracker.Clear();
    }

    private async Task NotificarPendientesAsync(CancellationToken ct)
    {
        var conAvisos = await db.Notificaciones.Select(n => n.UsuarioId).Distinct().ToListAsync(ct);
        var carnets = await db.Carnets
            .Include(c => c.Estudiante)
            .Include(c => c.Historial)
            .Where(c => !conAvisos.Contains(c.Estudiante.UsuarioId))
            .OrderBy(c => c.SolicitadoEn)
            .ToListAsync(ct);
        foreach (var carnet in carnets)
        {
            AgregarNotificaciones(carnet, carnet.Estudiante.UsuarioId);
        }
        await db.SaveChangesAsync(ct);
    }

    private async Task<List<Usuario>> CrearValidadoresAsync(string hash, CancellationToken ct)
    {
        var lista = new List<Usuario>();
        foreach (var (nombre, email, linea) in Validadores)
        {
            var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Email == email, ct);
            if (usuario is null)
            {
                usuario = new Usuario
                {
                    Nombre = nombre,
                    Email = email,
                    PasswordHash = hash,
                    Rol = Rol.VALIDADOR,
                    Linea = linea,
                    CreadoEn = ahora.AddDays(-90)
                };
                db.Usuarios.Add(usuario);
            }
            lista.Add(usuario);
        }
        await db.SaveChangesAsync(ct);
        return lista;
    }

    private async Task<(int Creados, int Omitidos, List<string> Errores)> CrearEstudiantesAsync(string hash, CancellationToken ct)
    {
        int creados = 0, omitidos = 0;
        var errores = new List<string>();

        foreach (var (documento, universidad, escenario) in Estudiantes)
        {
            BusquedaDocumento busqueda;
            try
            {
                busqueda = await uniConnect.BuscarPorDocumentoAsync(documento, ct);
            }
            catch (UniConnectNoDisponibleException ex)
            {
                throw new InvalidOperationException($"UniConnect no está disponible: {ex.Message}");
            }

            var registro = universidad.Length == 0
                ? busqueda.Datos.FirstOrDefault(r => r.Estado == "ACTIVO") ?? busqueda.Datos.FirstOrDefault()
                : busqueda.Datos.FirstOrDefault(r => r.Universidad == universidad);
            if (registro is null)
            {
                if (universidad.Length > 0)
                {
                    errores.Add($"CI {documento} no encontrado en {universidad}");
                }
                continue;
            }

            var email = registro.Email.Trim().ToLowerInvariant();
            if (await db.Estudiantes.AnyAsync(e => e.Universidad == registro.Universidad && e.CodRegistro == registro.CodRegistro, ct) ||
                await db.Usuarios.AnyAsync(u => u.Email == email, ct))
            {
                omitidos++;
                continue;
            }

            var usuario = new Usuario
            {
                Nombre = registro.NombreCompleto,
                Email = email,
                PasswordHash = hash,
                Rol = Rol.ESTUDIANTE,
                CreadoEn = ahora.AddDays(-Dias(40, 120))
            };
            var estudiante = new Estudiante
            {
                Usuario = usuario,
                Documento = documento,
                Universidad = registro.Universidad,
                CodRegistro = registro.CodRegistro,
                NombreCompleto = registro.NombreCompleto,
                Carrera = registro.Carrera,
                Semestre = registro.Semestre,
                EmailInstitucional = email,
                EstadoAcademico = escenario == Escenario.DesactualizadoEnUniConnect ? "ACTIVO" : registro.Estado,
                UltimaVerificacion = escenario == Escenario.DesactualizadoEnUniConnect ? ahora.AddDays(-3) : ahora.AddHours(-Dias(1, 20))
            };
            usuario.Estudiante = estudiante;
            db.Usuarios.Add(usuario);

            if (escenario == Escenario.Renovado)
            {
                var anterior = ConstruirCarnet(estudiante, Escenario.Vencido, registro.Estado);
                anterior.SolicitadoEn = ahora.AddMonths(-opciones.CarnetVigenciaMeses).AddDays(-Dias(20, 40));
                ReajustarFechas(anterior);
                db.Carnets.Add(anterior);
                await db.SaveChangesAsync(ct);
            }

            var carnet = ConstruirCarnet(estudiante, escenario == Escenario.Renovado ? Escenario.Activo : escenario, registro.Estado);
            if (escenario == Escenario.Renovado)
            {
                carnet.SolicitadoEn = ahora.AddDays(-Dias(5, 15));
                ReajustarFechas(carnet);
            }
            db.Carnets.Add(carnet);
            await db.SaveChangesAsync(ct);
            creados++;
        }

        return (creados, omitidos, errores);
    }

    private Carnet ConstruirCarnet(Estudiante estudiante, Escenario escenario, string estadoUniConnect)
    {
        var meses = opciones.CarnetVigenciaMeses;
        var solicitado = ahora.AddDays(-Dias(35, 150)).AddHours(-Dias(0, 10));
        var carnet = new Carnet
        {
            Estudiante = estudiante,
            FotoDatos = Avatar(estudiante.NombreCompleto),
            FotoTipo = "image/svg+xml",
            SolicitadoEn = solicitado
        };

        Historial(carnet, null, EstadoCarnet.SOLICITADO, "Solicitud enviada por el estudiante", estudiante.NombreCompleto, solicitado);

        void Emitir(DateTime emitido)
        {
            carnet.Estado = EstadoCarnet.ACTIVO;
            carnet.EmitidoEn = emitido;
            carnet.VenceEn = emitido.AddMonths(meses);
            carnet.VersionQr = 2;
            Historial(carnet, EstadoCarnet.SOLICITADO, EstadoCarnet.ACTIVO, "Aprobado por la Secretaría de Movilidad", opciones.AdminNombre, emitido);
        }

        switch (escenario)
        {
            case Escenario.Activo:
            case Escenario.DesactualizadoEnUniConnect:
                Emitir(solicitado.AddDays(1));
                break;

            case Escenario.PorVencer:
                carnet.SolicitadoEn = ahora.AddMonths(-meses).AddDays(4);
                carnet.Historial.Clear();
                Historial(carnet, null, EstadoCarnet.SOLICITADO, "Solicitud enviada por el estudiante", estudiante.NombreCompleto, carnet.SolicitadoEn);
                Emitir(carnet.SolicitadoEn.AddDays(1));
                break;

            case Escenario.Solicitado:
                carnet.SolicitadoEn = ahora.AddHours(-Dias(2, 40));
                carnet.Historial.Clear();
                Historial(carnet, null, EstadoCarnet.SOLICITADO, "Solicitud enviada por el estudiante", estudiante.NombreCompleto, carnet.SolicitadoEn);
                break;

            case Escenario.Rechazado:
                carnet.Estado = EstadoCarnet.RECHAZADO;
                carnet.Motivo = "La foto no permite identificar al titular";
                Historial(carnet, EstadoCarnet.SOLICITADO, EstadoCarnet.RECHAZADO, carnet.Motivo, opciones.AdminNombre, solicitado.AddDays(1));
                break;

            case Escenario.SuspendidoManual:
                Emitir(solicitado.AddDays(1));
                carnet.Estado = EstadoCarnet.SUSPENDIDO;
                carnet.Motivo = "Uso indebido reportado por un chofer de la Línea 72";
                Historial(carnet, EstadoCarnet.ACTIVO, EstadoCarnet.SUSPENDIDO, carnet.Motivo, opciones.AdminNombre, ahora.AddDays(-3));
                break;

            case Escenario.SuspendidoAutomatico:
                Emitir(solicitado.AddDays(1));
                carnet.Estado = EstadoCarnet.SUSPENDIDO;
                carnet.SuspensionAutomatica = true;
                carnet.Motivo = $"UniConnect reporta al estudiante como {estadoUniConnect}";
                Historial(carnet, EstadoCarnet.ACTIVO, EstadoCarnet.SUSPENDIDO, carnet.Motivo, "Revalidación automática", ahora.AddDays(-2));
                break;

            case Escenario.Vencido:
                carnet.SolicitadoEn = ahora.AddMonths(-meses).AddDays(-12);
                carnet.Historial.Clear();
                Historial(carnet, null, EstadoCarnet.SOLICITADO, "Solicitud enviada por el estudiante", estudiante.NombreCompleto, carnet.SolicitadoEn);
                Emitir(carnet.SolicitadoEn.AddDays(1));
                carnet.Estado = EstadoCarnet.VENCIDO;
                carnet.Motivo = "Terminó el periodo de vigencia";
                Historial(carnet, EstadoCarnet.ACTIVO, EstadoCarnet.VENCIDO, carnet.Motivo, "Revalidación automática", carnet.VenceEn!.Value);
                break;
        }

        return carnet;
    }

    private void ReajustarFechas(Carnet carnet)
    {
        var historial = carnet.Historial.OrderBy(h => h.Fecha).ToList();
        if (historial.Count == 0)
        {
            return;
        }
        var desplazamiento = carnet.SolicitadoEn - historial[0].Fecha;
        foreach (var h in historial)
        {
            h.Fecha += desplazamiento;
        }
        if (carnet.EmitidoEn is not null)
        {
            carnet.EmitidoEn = carnet.EmitidoEn.Value + desplazamiento;
            carnet.VenceEn = carnet.EmitidoEn.Value.AddMonths(opciones.CarnetVigenciaMeses);
            var vencimiento = historial.FirstOrDefault(h => h.A == EstadoCarnet.VENCIDO);
            if (vencimiento is not null)
            {
                vencimiento.Fecha = carnet.VenceEn.Value;
            }
        }
    }

    private void AgregarNotificaciones(Carnet carnet, Guid usuarioId)
    {
        var ordenado = carnet.Historial.OrderBy(h => h.Fecha).ToList();
        foreach (var h in ordenado)
        {
            var tipo = (h.De, h.A) switch
            {
                (null, _) => TipoNotificacion.CARNET_SOLICITADO,
                (EstadoCarnet.SOLICITADO, EstadoCarnet.ACTIVO) => TipoNotificacion.CARNET_APROBADO,
                (EstadoCarnet.SUSPENDIDO, EstadoCarnet.ACTIVO) => TipoNotificacion.CARNET_REACTIVADO,
                (_, EstadoCarnet.RECHAZADO) => TipoNotificacion.CARNET_RECHAZADO,
                (_, EstadoCarnet.SUSPENDIDO) => TipoNotificacion.CARNET_SUSPENDIDO,
                _ => TipoNotificacion.CARNET_VENCIDO
            };

            var evento = new EventoCarnet(carnet.Id, carnet.Numero, usuarioId, carnet.Estudiante.NombreCompleto,
                carnet.Estudiante.EmailInstitucional, tipo, h.De, h.A, h.Motivo, carnet.VenceEn, h.Fecha);
            var (titulo, mensaje) = MensajesCarnet.Para(evento);

            db.Notificaciones.Add(new Notificacion
            {
                UsuarioId = usuarioId,
                Tipo = tipo,
                Titulo = titulo,
                Mensaje = mensaje,
                Fecha = h.Fecha,
                Leida = h != ordenado[^1]
            });
        }
    }

    private async Task<int> CrearValidacionesAsync(List<Usuario> validadores, CancellationToken ct)
    {
        if (await db.Validaciones.AnyAsync(ct))
        {
            return 0;
        }

        var carnets = await db.Carnets.Include(c => c.Estudiante).Include(c => c.Historial).ToListAsync(ct);
        var nuevas = new List<Validacion>();
        var hoy = Tiempo.InicioDelDiaUtc(ahora);
        var lineasHabituales = carnets
            .Select(c => c.EstudianteId)
            .Distinct()
            .ToDictionary(id => id, _ => new[] { validadores[azar.Next(validadores.Count)], validadores[azar.Next(validadores.Count)] });

        for (var dia = DiasDeHistorial; dia >= 0; dia--)
        {
            var inicioDia = hoy.AddDays(-dia);
            var diaSemana = Tiempo.ALocal(inicioDia.AddHours(12)).DayOfWeek;
            var factor = diaSemana switch
            {
                DayOfWeek.Sunday => 0.25,
                DayOfWeek.Saturday => 0.55,
                _ => 1.0
            };
            var validasDelDia = 0;

            foreach (var carnet in carnets.Where(c => c.EmitidoEn is not null && c.EmitidoEn < inicioDia))
            {
                var fin = carnet.Historial
                    .Where(h => h.A is EstadoCarnet.SUSPENDIDO or EstadoCarnet.VENCIDO)
                    .Select(h => (DateTime?)h.Fecha)
                    .Min();
                var activoEseDia = fin is null || fin > inicioDia.AddDays(1);

                if (activoEseDia)
                {
                    var viajes = Viajes(factor);
                    if (dia == 0)
                    {
                        viajes = Math.Min(viajes, 2);
                    }
                    for (var i = 0; i < viajes; i++)
                    {
                        var validador = lineasHabituales[carnet.EstudianteId][azar.Next(2)];
                        nuevas.Add(Nueva(carnet, validador, inicioDia, HoraPico(i), true, MotivosValidacion.Valido));
                        validasDelDia++;
                    }
                }
                else if (carnet.Estado == EstadoCarnet.SUSPENDIDO && fin is not null && inicioDia - fin.Value < TimeSpan.FromDays(10) && azar.Next(0, 4) == 0)
                {
                    var motivo = carnet.SuspensionAutomatica ? MotivosValidacion.InscripcionInactiva : MotivosValidacion.CarnetSuspendido;
                    nuevas.Add(Nueva(carnet, validadores[azar.Next(validadores.Count)], inicioDia, HoraPico(azar.Next(3)), false, motivo));
                }
                else if (carnet.Estado == EstadoCarnet.VENCIDO && fin is not null && inicioDia - fin.Value < TimeSpan.FromDays(5) && azar.Next(0, 3) == 0)
                {
                    nuevas.Add(Nueva(carnet, validadores[azar.Next(validadores.Count)], inicioDia, HoraPico(0), false, MotivosValidacion.CarnetVencido));
                }
            }

            var activos = carnets.Where(c => c.Estado == EstadoCarnet.ACTIVO && c.EmitidoEn < inicioDia).ToList();
            var rechazos = Math.Max(1, (int)Math.Round(validasDelDia * 0.04));
            for (var i = 0; i < rechazos && activos.Count > 0; i++)
            {
                var carnet = activos[azar.Next(activos.Count)];
                var validador = validadores[azar.Next(validadores.Count)];
                var opcion = azar.Next(0, 10);
                nuevas.Add(opcion switch
                {
                    < 5 => Nueva(carnet, validador, inicioDia, HoraPico(azar.Next(3)), false, MotivosValidacion.QrExpirado),
                    < 7 => Nueva(null, validador, inicioDia, HoraPico(azar.Next(3)), false, MotivosValidacion.QrInvalido),
                    < 9 => Nueva(carnet, validador, inicioDia, HoraPico(azar.Next(3)), false, MotivosValidacion.QrReemplazado),
                    _ => Nueva(carnet, validador, inicioDia, HoraPico(2), false, MotivosValidacion.LimiteDiario)
                });
            }
        }

        nuevas.RemoveAll(v => v.Fecha > ahora);
        db.Validaciones.AddRange(nuevas);
        await db.SaveChangesAsync(ct);
        return nuevas.Count;
    }

    private int Viajes(double factor)
    {
        var tirada = azar.NextDouble();
        var base_ = tirada switch
        {
            < 0.15 => 0,
            < 0.40 => 1,
            < 0.90 => 2,
            _ => 3
        };
        return (int)Math.Round(base_ * factor + (azar.NextDouble() < factor * 0.3 ? 0.4 : 0));
    }

    private int HoraPico(int viaje) => (viaje % 3) switch
    {
        0 => azar.Next(6 * 60 + 15, 8 * 60 + 45),
        1 => azar.Next(12 * 60, 14 * 60 + 15),
        _ => azar.Next(17 * 60 + 30, 20 * 60 + 30)
    };

    private Validacion Nueva(Carnet? carnet, Usuario validador, DateTime inicioDia, int minutos, bool valido, string motivo)
    {
        return new Validacion
        {
            CarnetId = carnet?.Id,
            ValidadorId = validador.Id,
            Fecha = inicioDia.AddMinutes(minutos),
            Valido = valido,
            Motivo = motivo,
            Linea = validador.Linea,
            VerificadoEnLinea = azar.Next(0, 20) != 0
        };
    }

    private static void Historial(Carnet carnet, EstadoCarnet? de, EstadoCarnet a, string motivo, string actor, DateTime fecha)
    {
        carnet.Historial.Add(new HistorialCarnet { CarnetId = carnet.Id, De = de, A = a, Motivo = motivo, Actor = actor, Fecha = fecha });
    }

    private int Dias(int minimo, int maximo) => azar.Next(minimo, maximo);

    private byte[] Avatar(string nombre)
    {
        var partes = nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var iniciales = string.Concat(partes.Take(2).Select(p => char.ToUpperInvariant(p[0])));
        var color = Colores[nombre.Sum(c => c) % Colores.Length];
        var svg = $"""
            <svg xmlns="http://www.w3.org/2000/svg" width="300" height="300" viewBox="0 0 300 300">
              <rect width="300" height="300" fill="{color}"/>
              <circle cx="150" cy="118" r="58" fill="#ffffff" fill-opacity="0.25"/>
              <rect x="62" y="190" width="176" height="110" rx="88" fill="#ffffff" fill-opacity="0.25"/>
              <text x="150" y="138" font-family="Arial, sans-serif" font-size="64" font-weight="700" fill="#ffffff" text-anchor="middle">{iniciales}</text>
            </svg>
            """;
        return System.Text.Encoding.UTF8.GetBytes(svg);
    }
}
