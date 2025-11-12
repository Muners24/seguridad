using Datos;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Presentacion.Components;
using Presentacion.Components.Account;
using Presentacion.Data;
using Presentacion.Helper;
using Datos.IRepositorios.PlnesDeEstudio;
using Datos.Repositorios.PlanesDeEstudio;
using Entidades.PerfilesDTO.PlanesDeEstudio;
using Negocios.Repositorios.PlanesDeEstudio;
using Negocios.Repositorios.HoraUniversitaria;
using Servicios.Repositorios.PlanesDeEstudio;
using Servicios.Repositorios.HoraUniversitaria;
using Datos.Repositorios.HoraUniversitaria;
using Datos.IRepositorios.HoraUniversitaria;
using Datos.IRepositorios.Reportes;
using Datos.Repositorios.Reportes;
using Negocios.Repositorios.Reportes;
using Servicios.Repositorios.Reportes;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();


/*********************************************************************************************************
*                     Servicios agregados para el proyecto                                               *
*********************************************************************************************************/

//CONTEXTOS

// Configuración de la conexion
var connectionString = builder.Configuration.GetConnectionString("ConexionBD")
  ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Contexto para la gestion de usuarios creado para las cuentas individuales
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

// Contexto de base de datos (ContextoBD) configurada en la capa de datos
builder.Services.AddDbContext<D_ContextoBD>(options => options.UseSqlServer(connectionString));

// Registro del repositorios de carreras
builder.Services.AddScoped<ICarreraRepositorio, CarreraRepositorio>();
builder.Services.AddScoped<IMateriaRepositorio, MateriaRepositorio>();
builder.Services.AddScoped<IPlanEstudioRepositorio, PlanEstudioRepositorio>();

// Inyección de dependencias para la capa de datos y servicios
builder.Services.AddScoped<CarreraRepositorio>();
builder.Services.AddScoped<CarreraNegocios>();
builder.Services.AddScoped<CarreraServicios>();

builder.Services.AddScoped<MateriaRepositorio>();
builder.Services.AddScoped<MateriaNegocios>();
builder.Services.AddScoped<MateriaServicios>();

builder.Services.AddScoped<PlanEstudioRepositorio>();
builder.Services.AddScoped<PlanEstudioNegocios>();
builder.Services.AddScoped<PlanEstudioServicios>();


// Horas Universitarias
// Registro del repositorios
builder.Services.AddScoped<IHoraUniversitariaRepositorio, HoraUniversitariaRepositorio>();
builder.Services.AddScoped<IActividadRepositorio, ActividadRepositorio>();
builder.Services.AddScoped<IAsistenciaRepositorio, AsistenciaRepositorio>();
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<IAlumnoRepositorio, AlumnoRepositorio>();
builder.Services.AddScoped<IReportesRepositorio, ReportesRepositorio>();

// Inyección de dependencias para la capa de datos y servicios
builder.Services.AddScoped<HoraUniversitariaNegocios>();
builder.Services.AddScoped<HoraUniversitariaServicios>();
builder.Services.AddScoped<Negocios.Repositorios.Actividad.ActividadNegocios>();
builder.Services.AddScoped<ActividadServicios>();
builder.Services.AddScoped<Datos.Repositorios.HoraUniversitaria.PosterNegocios>();
builder.Services.AddScoped<Servicios.Repositorios.HoraUniversitaria.PosterServicios>();

builder.Services.AddScoped<CertificadoNegocios>();
builder.Services.AddScoped<CertificadoServicios>();

// Reportes
// Inyección de dependencias para la capa de datos y servicios de reportes
builder.Services.AddScoped<ReportesRepositorio>();
builder.Services.AddScoped<ReportesNegocios>();
builder.Services.AddScoped<ExportacionServicios>();
builder.Services.AddScoped<ReportesServicios>();

// Servicio de estado para reportes (Singleton para mantener datos durante la sesión)
builder.Services.AddSingleton<EstadoReportesServicio>();



// Inyeccion para login
builder.Services.AddSingleton<UsuarioSesionService>();


// Servicios adicionales
builder.Services.AddScoped<UsuarioNegocios>();
builder.Services.AddScoped<UsuarioServicios>();
builder.Services.AddScoped<AsistenciaNegocios>();
builder.Services.AddScoped<AsistenciaServicios>();
builder.Services.AddScoped<Correo>();

// Inyeccion de dependecia para SweeetAlert
builder.Services.AddScoped<SweetAlertServicios>();


//Este servicio es importante para detallar los erreres en tiempo de ejecución
builder.Services.AddServerSideBlazor(options =>
{
    options.DetailedErrors = true; // Habilita errores detallados
});

// En ConfigureServices
builder.Services.AddAutoMapper(typeof(CarreraProfile));

//Servicio para Quill Editor
builder.Services.AddHttpClient(); // Agrega este registro


/***********************************************************************************************************/




builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();

// Endpoints para descarga de reportes Excel
app.MapGet("/api/reportes/descargar-estadisticas", async (ReportesServicios reportesServicios, string? fechaInicio, string? fechaFin) =>
{
    try
    {
        var filtros = new Entidades.DTO.Reportes.FiltrosReporteDTO();
        if (DateTime.TryParse(fechaInicio, out var inicio))
            filtros.FechaInicio = inicio;
        if (DateTime.TryParse(fechaFin, out var fin))
            filtros.FechaFin = fin;

        var resultado = await reportesServicios.DescargarReporteEstadisticasExcel(filtros);
        if (!string.IsNullOrEmpty(resultado.Base64))
        {
            var bytes = Convert.FromBase64String(resultado.Base64);
            return Results.File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{resultado.NombreArchivo}.xlsx");
        }
        return Results.BadRequest("Error al generar el reporte");
    }
    catch (Exception ex)
    {
        return Results.BadRequest($"Error: {ex.Message}");
    }
});

app.MapGet("/api/reportes/descargar-asistencia", async (ReportesServicios reportesServicios, string? fechaInicio, string? fechaFin) =>
{
    try
    {
        var filtros = new Entidades.DTO.Reportes.FiltrosReporteDTO();
        if (DateTime.TryParse(fechaInicio, out var inicio))
            filtros.FechaInicio = inicio;
        if (DateTime.TryParse(fechaFin, out var fin))
            filtros.FechaFin = fin;

        var resultado = await reportesServicios.DescargarReporteAsistenciaExcel(filtros);
        if (!string.IsNullOrEmpty(resultado.Base64))
        {
            var bytes = Convert.FromBase64String(resultado.Base64);
            return Results.File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{resultado.NombreArchivo}.xlsx");
        }
        return Results.BadRequest("Error al generar el reporte");
    }
    catch (Exception ex)
    {
        return Results.BadRequest($"Error: {ex.Message}");
    }
});

app.MapGet("/api/reportes/descargar-actividades", async (ReportesServicios reportesServicios, string? fechaInicio, string? fechaFin) =>
{
    try
    {
        var filtros = new Entidades.DTO.Reportes.FiltrosReporteDTO();
        if (DateTime.TryParse(fechaInicio, out var inicio))
            filtros.FechaInicio = inicio;
        if (DateTime.TryParse(fechaFin, out var fin))
            filtros.FechaFin = fin;

        var resultado = await reportesServicios.DescargarReporteActividadesExcel(filtros);
        if (!string.IsNullOrEmpty(resultado.Base64))
        {
            var bytes = Convert.FromBase64String(resultado.Base64);
            return Results.File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{resultado.NombreArchivo}.xlsx");
        }
        return Results.BadRequest("Error al generar el reporte");
    }
    catch (Exception ex)
    {
        return Results.BadRequest($"Error: {ex.Message}");
    }
});

app.MapGet("/api/reportes/descargar-completo", async (ReportesServicios reportesServicios, string? fechaInicio, string? fechaFin) =>
{
    try
    {
        var filtros = new Entidades.DTO.Reportes.FiltrosReporteDTO();
        if (DateTime.TryParse(fechaInicio, out var inicio))
            filtros.FechaInicio = inicio;
        if (DateTime.TryParse(fechaFin, out var fin))
            filtros.FechaFin = fin;

        var resultado = await reportesServicios.DescargarReporteCompletoExcel(filtros);
        if (!string.IsNullOrEmpty(resultado.Base64))
        {
            var bytes = Convert.FromBase64String(resultado.Base64);
            return Results.File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{resultado.NombreArchivo}.xlsx");
        }
        return Results.BadRequest("Error al generar el reporte");
    }
    catch (Exception ex)
    {
        return Results.BadRequest($"Error: {ex.Message}");
    }
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

app.Run();
