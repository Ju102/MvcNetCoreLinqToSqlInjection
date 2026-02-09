using MvcNetCoreLinqToSqlInjection.Interfaces;
using MvcNetCoreLinqToSqlInjection.Models;
using MvcNetCoreLinqToSqlInjection.Repositories;

Coche car = new Coche()
{
    Marca = "Range Rover",
    Modelo = "Land Rover",
    Imagen = "landrover.png",
    Velocidad = 0,
    VelocidadMaxima = 290,
};

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Resolvemos el servicio Coche para la inyección
// builder.Services.AddTransient<Coche>(); transient
// builder.Services.AddSingleton<ICoche, Coche>(); singleton
// builder.Services.AddSingleton<ICoche, CocheDeportivo>(); // singleton

builder.Services.AddSingleton<ICoche, Coche>(x => car);

// NOTA: los repositorios suelen ser de tipo Transient.
// builder.Services.AddTransient<RepositoryDoctoresSQLServer>();
// builder.Services.AddTransient<RepositoryDoctoresOracle>();
//builder.Services.AddTransient<IRepositoryDoctores, RepositoryDoctoresOracle>();
builder.Services.AddTransient<IRepositoryDoctores, RepositoryDoctoresSQLServer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
