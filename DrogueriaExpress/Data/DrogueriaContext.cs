using Microsoft.EntityFrameworkCore;
using DrogueriaExpress.Models;

namespace DrogueriaExpress.Data;

public class DrogueriaContext : DbContext
{
    public DrogueriaContext(DbContextOptions<DrogueriaContext> options) : base(options) { }
    public DbSet<Producto> Productos => Set<Producto>();
}