using Microsoft.EntityFrameworkCore;
using PayrollAPI.API.Models;

namespace PayrollAPI.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Area> Areas { get; set; }
        public DbSet<Nomina> Nominas { get; set; }
    }
}