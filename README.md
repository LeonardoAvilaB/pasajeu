# PasajeU

Carnet digital de **pasaje estudiantil** para Santa Cruz de la Sierra, validado con **UniConnect SCZ**.

El estudiante se registra con su CI, PasajeU confirma en UniConnect que está **ACTIVO** en UDI, UPDS o UPSA, y la Secretaría Municipal de Movilidad aprueba su carnet. En el micro, el chofer escanea el QR del carnet y en segundos sabe si el pasajero tiene derecho a la tarifa estudiantil. Si el estudiante se gradúa o deja de estar inscrito, el carnet se suspende solo.

## Relación con UniConnect SCZ

PasajeU es un **sistema consumidor independiente**, igual que EmpleaU. No se conecta directamente con las universidades:

```
PasajeU  ──HTTP──▶  API Gateway (Nginx)  ──▶  UniConnect SCZ  ──▶  UDI · UPDS · UPSA
```

- Se autentica con una **cuenta de sistema** (rol `CONSULTA`) creada en UniConnect.
- Toda la comunicación pasa por `UniConnectClient` (`src/PasajeU.Server/UniConnect`).
- Tiene su propia base de datos (`pasajeu-db`).

Repositorio de UniConnect SCZ: https://github.com/LeonardoAvilaB/uniconnect-scz

## Estructura

| Proyecto | Descripción |
|---|---|
| `src/PasajeU.Server` | API REST en ASP.NET Core (.NET 10) + Entity Framework Core + PostgreSQL. También sirve la app Blazor (puerto 5080) |
| `src/PasajeU.Client` | Blazor WebAssembly instalable en el celular (PWA) |
| `src/PasajeU.Shared` | DTOs y enumeraciones compartidos |
| `docker-compose.yml` | Base de datos `pasajeu-db` (PostgreSQL, puerto 5436) |

## Roles

| Rol | Qué hace |
|---|---|
| ESTUDIANTE | Se registra con su CI, solicita el carnet con su foto y muestra su QR |
| VALIDADOR | Chofer o inspector: escanea el QR en el micro |
| ADMIN | Secretaría de Movilidad: aprueba solicitudes, suspende o reactiva carnets, gestiona validadores y ve reportes |

## Funcionalidades

- Registro verificado con UniConnect: CI, elección de universidad (si estudia en dos) y código al correo institucional.
- Solicitud del carnet con foto; al aprobar se vuelve a consultar UniConnect.
- QR firmado (HMAC) que se renueva cada 5 minutos, así una captura de pantalla deja de servir.
- Validación en el micro con la cámara del celular, desde una imagen o pegando el código.
- Límite de usos por día.
- Revalidación automática cada hora: suspende a quien ya no está ACTIVO, reactiva a quien vuelve a estarlo, vence carnets y avisa a quien está por vencer. El administrador también puede ejecutarla con un botón.
- Si UniConnect no responde, se usa el último dato conocido (máximo 24 horas) y el chofer ve el aviso.
- Avisos para el estudiante en la aplicación y por correo (simulado en consola).
- Panel con indicadores, estado de UniConnect y gráficos de validaciones, rechazos y líneas.

## Patrones de diseño

| Patrón | Dónde |
|---|---|
| State | `Carnets/Estados`: cada estado (Solicitado, Activo, Suspendido, Vencido, Rechazado) decide qué transiciones permite |
| Chain of Responsibility | `Validaciones/Cadena`: firma del QR → QR vigente → carnet existente → vigencia → estado → inscripción ACTIVA en UniConnect → límite diario |
| Proxy | `ServicioAcademicoConCache`: mismo contrato que `ServicioAcademicoUniConnect`, agrega caché y respaldo cuando UniConnect no responde |
| Observer | `PublicadorEventosCarnet` avisa a `NotificacionEnAppObservador`, `CorreoEstudianteObservador` y `BitacoraObservador` |
| Facade | `UniConnectClient` oculta el login de sistema, el token y las llamadas al gateway; `ApiCliente` concentra las llamadas de la app Blazor |
| Strategy | `IEnvioCorreo`: el envío de correos se cambia (consola hoy, SMTP después) sin tocar el resto |

## Puesta en marcha

Requisitos: SDK de .NET 10 o superior, Docker y UniConnect SCZ en ejecución con su gateway en `http://localhost`.

1. Configuración: copie `.env.example` a `.env` (en la raíz) y complete las contraseñas y los secretos (`JWT_SECRET` y `QR_SECRET` de al menos 32 caracteres).
   ```bash
   copy .env.example .env
   ```
2. Base de datos:
   ```bash
   docker compose up -d
   ```
3. Cuenta de sistema en UniConnect (con un token de ADMIN de UniConnect):
   ```http
   POST http://localhost/api/usuarios
   { "nombre": "Sistema PasajeU", "email": "pasajeu@sistemas.uniconnect.bo", "password": "...", "rol": "CONSULTA" }
   ```
   La misma contraseña va en `UNICONNECT_PASSWORD`.
4. Ejecutar:
   ```bash
   dotnet run --project src/PasajeU.Server
   ```
   - App: http://localhost:5080
   - Swagger: http://localhost:5080/swagger
   - Las tablas y el administrador (`ADMIN_EMAIL` / `ADMIN_PASSWORD`) se crean solos al iniciar.

En desarrollo los correos se muestran en la consola del servidor, incluido el código de verificación del registro.

### Datos de demostración

Con UniConnect y sus tres universidades en ejecución, defina `DEMO_PASSWORD` en `.env` y ejecute:

```bash
dotnet run --project src/PasajeU.Server -- --semilla-demo
```

Crea datos para que el sistema se vea en funcionamiento:

- 10 validadores (choferes e inspectores de distintas líneas, como `chofer.l18@pasajeu.bo`) y una operadora de la Secretaría (`operadora@pasajeu.bo`, rol ADMIN).
- Unos 45 estudiantes verificados en UniConnect (cuenta = correo institucional) con carnets en todos los estados: activos, en revisión, rechazado, suspendidos, vencidos y renovados.
- Un mes de validaciones con horas pico (mañana, mediodía y tarde), menos viajes los fines de semana y algunos rechazos.
- Avisos para cada estudiante según el historial de su carnet.

Todas las cuentas usan `DEMO_PASSWORD`. Se puede ejecutar varias veces: omite lo que ya existe.

### Usar el validador en el celular

La cámara del navegador solo funciona en `localhost` o con `https`. Para probar en el celular dentro de la misma red, use la opción **Desde imagen** (foto del QR) o publique la app con https.

## Autor

Leonardo Avila Bejarano · Ingeniería de Sistemas, UPDS · Programación IV
