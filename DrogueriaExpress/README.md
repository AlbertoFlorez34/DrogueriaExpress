
### sowftware para gestionar el inventario de una droguería usando ASP.NET Core MVC y Entity Framework Core.
1. crear proyecto app web mvc
 2. ### instalar EntityFrameworkCore
EntityFrameworkCore
Microsoft.EntityFrameworkCore.SqlServer
Microsoft.EntityFrameworkCore.tools

3. ### crear archivo Producto.cs en carpeta Models ###########
El Modelo (Models/Producto.cs)
Aquí definimos qué datos tiene un medicamento:



namespace DrogueriaExpress.Models;

public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
}

4. ##### el contexto
 crear carpeta Data
 crear archivo DrogueriaContext.cs en carpeta Data
 agregar el siguiente codigo


El Contexto (Data/DrogueriaContext.cs)




using Microsoft.EntityFrameworkCore;
using DrogueriaExpress.Models;

namespace DrogueriaExpress.Data;

public class DrogueriaContext : DbContext
{
    public DrogueriaContext(DbContextOptions<DrogueriaContext> options) : base(options) { }
    public DbSet<Producto> Productos => Set<Producto>();
}

5. ##### crear el controlador
crear carpeta Controllers
crear archivo InventarioController.cs en carpeta Controllers
agregar el siguiente codigo


El Controlador (Controllers/InventarioController.cs)
Este es el cerebro que conecta la base de datos con la pantalla:



using Microsoft.AspNetCore.Mvc;
using DrogueriaExpress.Data;
using DrogueriaExpress.Models;
using Microsoft.EntityFrameworkCore;

namespace DrogueriaExpress.Controllers;

public class InventarioController : Controller
{
    private readonly DrogueriaContext _context;

    public InventarioController(DrogueriaContext context) => _context = context;

    // Listar productos
    public async Task<IActionResult> Index()
    {
        var productos = await _context.Productos.ToListAsync();
        return View(productos);
    }

    // Pantalla para crear
    public IActionResult Crear() => View();

    // Guardar el producto
    [HttpPost]
    public async Task<IActionResult> Crear(Producto producto)
    {
        _context.Add(producto);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}


6. ###  crear la vista 


crear carpeta Inventario dentro de Views, crear archivo Index.cshtml en la carpeta Inventario

La Vista (Views/Inventario/Index.cshtml)
Para que se vea como un sistema real, usamos una tabla de HTML:

HTML

@model IEnumerable<DrogueriaExpress.Models.Producto>

<div class="container">
    <h2 class="mt-4">💊 Inventario de Droguería</h2>
    <a asp-action="Crear" class="btn btn-primary mb-3">Agregar Medicamento</a>

    <table class="table table-bordered table-striped">
        <thead class="table-dark">
            <tr>
                <th>Nombre</th>
                <th>Precio</th>
                <th>Stock</th>
            </tr>
        </thead>
        <tbody>
            @foreach (var item in Model) {
                <tr>
                    <td>@item.Nombre</td>
                    <td>@item.Precio.ToString("C")</td>
                    <td>@item.Stock unidades</td>
                </tr>
            }
        </tbody>
    </table>
</div>


7. ################################# cadena de conexion ###############
 abrir appsettings.json
agregar la cadena de conexion
quedaria asi:

{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DrogueriaDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}


8. ### program.cs ##############################
  abrir Program.cs
  reemplazar el contenido con el siguiente codigo
  Configurar Servicios
  configurar el pipeline (middleware)
  Definir que la página de inicio es nuestro Inventario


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


9. ### Crea la base de datos ########################

Crea la base de datos: Abre la Consola de Administrador de Paquetes y corre:

Add-Migration InicialDrogueria

Update-Database


10. ### Crea la Vista "Crear" #######################
Crea la Vista "Crear": Falta el archivo donde escribes el nombre del remedio. Crea un archivo en Views/Inventario/Crear.cshtml y pega esto:

HTML

@model DrogueriaExpress.Models.Producto

<div class="container">
    <h4>Agregar Nuevo Medicamento</h4>
    <form asp-action="Crear">
        <div class="form-group mb-3">
            <label>Nombre del Producto</label>
            <input asp-for="Nombre" class="form-control" placeholder="Ej: Paracetamol" required />
        </div>
        <div class="form-group mb-3">
            <label>Precio</label>
            <input asp-for="Precio" type="number" step="0.01" class="form-control" required />
        </div>
        <div class="form-group mb-3">
            <label>Stock Inicial</label>
            <input asp-for="Stock" type="number" class="form-control" required />
        </div>
        <button type="submit" class="btn btn-success">Guardar Producto</button>
        <a asp-action="Index" class="btn btn-secondary">Volver</a>
    </form>
</div>

11. ###  start debugging f5 #########