using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TicketSale.Data;
using TicketSale.Dtos;
using TicketSale.Middlewares;
using TicketSale.Repositorios;
using TicketSale.Servicios;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(opciones =>
    {
        // Los errores de validación ([Required], [StringLength]...) salen con el mismo formato que los demás errores.
        opciones.InvalidModelStateResponseFactory = contexto =>
        {
            // SelectMany aplana la lista de listas de errores en una sola lista.
            List<string> errores = contexto.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "La petición no es válida" : e.ErrorMessage)
                .ToList();

            ErrorResponse respuesta = new(400, string.Join(" | ", errores));
            return new BadRequestObjectResult(respuesta);
        };
    });

builder.Services.AddOpenApi();

string jwtClave = builder.Configuration["Jwt:ClaveSecreta"] ?? "ClaveSuperSecretaTicketSale2026!MuySegura123";
string issuer = builder.Configuration["Jwt:Issuer"] ?? "TicketSale";
string audience = builder.Configuration["Jwt:Audience"] ?? "TicketSaleUsers";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtClave)),
            ClockSkew = TimeSpan.Zero
        };

        // 401 y 403 también responden con el JSON estándar de errores (en vez de un cuerpo vacío).
        opciones.Events = new JwtBearerEvents
        {
            OnChallenge = async contexto =>
            {
                contexto.HandleResponse();
                contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await contexto.Response.WriteAsJsonAsync(
                    new ErrorResponse(401, "Debe iniciar sesión con un token válido"));
            },
            OnForbidden = async contexto =>
            {
                contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
                await contexto.Response.WriteAsJsonAsync(
                    new ErrorResponse(403, "No tiene permisos para realizar esta acción"));
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddDbContext<TicketSaleSqliteDbContext>(opciones =>
    opciones.UseSqlite(
        builder.Configuration.GetConnectionString("SQLite"),
        sqlite => sqlite.MigrationsAssembly(typeof(TicketSaleDbContext).Assembly.FullName)));
builder.Services.AddScoped<TicketSaleDbContext>(servicios =>
    servicios.GetRequiredService<TicketSaleSqliteDbContext>());

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Inyección de dependencias: repositorios (Scoped: uno por petición, igual que el DbContext)
builder.Services.AddScoped<IRepositorioClientes, RepositorioClientes>();
builder.Services.AddScoped<IRepositorioEventos, RepositorioEventos>();
builder.Services.AddScoped<IRepositorioTiposTicket, RepositorioTiposTicket>();
builder.Services.AddScoped<IRepositorioVentas, RepositorioVentas>();
builder.Services.AddScoped<IRepositorioTickets, RepositorioTickets>();

// Inyección de dependencias: servicios (los controladores usan las interfaces)
builder.Services.AddScoped<IServicioClientes, ServicioClientes>();
builder.Services.AddScoped<IServicioEventos, ServicioEventos>();
builder.Services.AddScoped<IServicioTiposTicket, ServicioTiposTicket>();
builder.Services.AddScoped<IServicioVentas, ServicioVentas>();
builder.Services.AddScoped<IServicioTickets, ServicioTickets>();
builder.Services.AddScoped<IServicioAuth, ServicioAuth>();

var app = builder.Build();

// El administrador se crea al iniciar (con los datos de appsettings.json -> "Admin")
// si todavía no existe en la base de datos.
using (IServiceScope alcance = app.Services.CreateScope())
{
    // Aplica las migraciones pendientes de SQLite.
    TicketSaleDbContext contexto = alcance.ServiceProvider.GetRequiredService<TicketSaleDbContext>();
    contexto.Database.Migrate();

    // El administrador se crea después de disponer de las tablas.
    alcance.ServiceProvider.GetRequiredService<IServicioAuth>().CrearAdminPorDefecto();
}

// Debe ir primero: atrapa las excepciones de todo lo que viene después.
app.UseMiddleware<ManejoErroresMiddleware>();

// Documentación OpenAPI: GET /openapi/v1.json (solo en desarrollo)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Encender la API
app.Run();
