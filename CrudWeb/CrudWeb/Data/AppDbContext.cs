using CrudWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudWeb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Persona> Personas => Set<Persona>();
        public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
        public DbSet<CuentaBancaria> CuentasBancarias { get; set; }


    }
}
