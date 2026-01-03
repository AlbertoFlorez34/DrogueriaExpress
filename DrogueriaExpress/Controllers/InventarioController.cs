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