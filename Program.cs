using Microsoft.EntityFrameworkCore;
using SimulacroCS.Data;
using SimulacroCS.Interfaces;
using SimulacroCS.Services; 

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));

// Servicios
builder.Services.AddScoped<IPropietarioServices, PropietarioServices>();
builder.Services.AddScoped<IMascotaServices, MascotaServices>();
builder.Services.AddScoped<IVeterinarioServices, VeterinarioServices>();
builder.Services.AddScoped<ICitaServices, CitaServices>();
builder.Services.AddScoped<ITratamientoServices, TratamientoServices>();
builder.Services.AddScoped<IHistorialServices, HistorialServices>();
builder.Services.AddScoped<IReporteServices, ReporteServices>();
builder.Services.AddScoped<IEmailServices, EmailServices>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

// 🔴 RUTA
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();