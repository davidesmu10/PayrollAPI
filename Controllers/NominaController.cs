using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayrollAPI.API.Data;
using PayrollAPI.API.Models;

namespace PayrollAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NominaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public NominaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CrearNomina(Nomina nomina)
        {
            // Cálculo automático
            nomina.TotalPago = nomina.DiasTrabajados * nomina.SalarioDiario;

            _context.Nominas.Add(nomina);
            _context.SaveChanges();

            return Ok(nomina);
        }

        [HttpGet]
        public IActionResult Get()
        {
            var data = _context.Nominas
                .Include(n => n.Empleado)
                .ThenInclude(e => e.Area);

            return Ok(data);
        }
    }
}