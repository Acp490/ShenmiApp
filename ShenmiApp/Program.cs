using Microsoft.EntityFrameworkCore;
using ShenmiApp.Data;

var builder = WebApplication.CreateBuilder(args);

// Cadena de conexión desde appsettings.json
var conString = builder.Configuration.GetConnectionString("conexion") ??
    throw new InvalidOperationException("Error: cadena de conexión 'conexion' no encontrada.");

// Registrar DbContext
    builder.Services.AddDbContext<ShenmiContext>(options =>
        options.UseMySql(
            conString,
            ServerVersion.Parse("10.4.32-mariadb")
        )
    );

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
