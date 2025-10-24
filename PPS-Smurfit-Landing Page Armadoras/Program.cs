using Microsoft.AspNetCore.Authentication.Cookies;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.BackgroundServices;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Repos;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Se cambia a logueo con cookie y clamis, ya no es necesario configurar el tiempo de sesion
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index"; // Si no está logueado, redirige acá
    });

builder.Services.AddAuthorization();

// Repositorio de usuarios (con cadena de conexión desde appsettings.json)
builder.Services.AddScoped<IUsuarioRepository>(
    _ => new UsuarioRepository(builder.Configuration["Db:ConnectionString"]));
builder.Services.AddScoped<IMaquinaRepository>(
    _ => new MaquinaRepository(builder.Configuration["Db:ConnectionString"]));
//builder.Services.AddScoped<ITallerRepository>(
//    _ => new TallerRepository(builder.Configuration["Db:ConnectionString"]));
builder.Services.AddScoped<IClienteRepository>(
    _ => new ClienteRepository(builder.Configuration["Db:ConnectionString"]));
builder.Services.AddScoped<IHistorialVisitasRepository>(
    _ => new HistorialVisitasRepository(builder.Configuration["Db:ConnectionString"]));
builder.Services.AddScoped<IMonitorRepository>(
    _ => new MonitorRepository(builder.Configuration["Db:ConnectionString"]));
builder.Services.AddScoped<IMarcaModeloRepository>(
    _ => new MarcaModeloRepository(builder.Configuration["Db:ConnectionString"]));

// Manager de usuarios
//builder.Services.AddScoped<IUsuarioManager, UsuarioManager>(); Esto sirve para modificar usuarios, si se desea en el futuro

// Servicios
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddHostedService<ProxPmNotificationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

//app.UseSession();
app.UseAuthentication();// se cambia de session a ésta.
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");//primero se muestra el view de login

app.Run();
