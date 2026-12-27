using System.Globalization;
using Microsoft.AspNetCore.Localization;
using MiniPideYa.Application;
using MiniPideYa.Infrastructure;
using MiniPideYa.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Servicios MVC y capas de la solución
builder.Services.AddControllersWithViews();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Cultura es-GT para formato consistente de moneda (Q) y fechas
var cultura = new CultureInfo("es-GT");
cultura.NumberFormat.CurrencySymbol = "Q";
cultura.NumberFormat.CurrencyDecimalSeparator = ".";
cultura.NumberFormat.CurrencyGroupSeparator = ",";
cultura.NumberFormat.NumberDecimalSeparator = ".";
cultura.NumberFormat.NumberGroupSeparator = ",";

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(cultura);
    options.SupportedCultures = [cultura];
    options.SupportedUICultures = [cultura];
});

var app = builder.Build();

// Crear carpeta Data si no existe y aplicar migraciones + datos semilla
var dataDir = Path.Combine(app.Environment.ContentRootPath, "Data");
Directory.CreateDirectory(dataDir);

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MiniPideYaDbContext>();
    await DbInitializer.InicializarAsync(dbContext);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseRequestLocalization();
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
