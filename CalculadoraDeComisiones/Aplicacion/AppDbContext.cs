using Microsoft.EntityFrameworkCore;
using CalculadoraDeComisiones.Core;

namespace CalculadoraDeComisiones.Aplicacion
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Nacion> Naciones { get; set; }
        public DbSet<Vendedor> Vendedores { get; set; }
    }
}