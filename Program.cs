using Microsoft.AspNetCore.Authentication.Cookies;
using RegistroVehicular.Data;
using RegistroVehicular.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Capa de acceso a datos (ADO.NET / SQL Server)
builder.Services.AddScoped<ConexionBD>();
builder.Services.AddScoped<VehiculoRepositorio>();
builder.Services.AddScoped<PropietarioRepositorio>();
builder.Services.AddScoped<UsuarioRepositorio>();

// Capa de servicios (lógica de negocio)
builder.Services.AddScoped<AutenticacionService>();
builder.Services.AddScoped<ReporteService>();

// Autenticación por cookies (login)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.LoginPath = "/Account/Login";
        opciones.AccessDeniedPath = "/Account/AccesoDenegado";
        opciones.ExpireTimeSpan = TimeSpan.FromHours(8);
        opciones.SlidingExpiration = true;
    });

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
