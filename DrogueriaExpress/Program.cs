using Microsoft.EntityFrameworkCore;
using DrogueriaExpress.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar Servicios
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<DrogueriaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// 2. Configurar el Pipeline (Middleware)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// 3. Definir que la página de inicio es nuestro Inventario
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Inventario}/{action=Index}/{id?}");

app.Run();