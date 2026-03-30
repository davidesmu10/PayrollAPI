using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayrollAPI.API.Data;
using PayrollAPI.API.Models;

namespace PayrollAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadoController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EmpleadoController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var empleados = _context.Empleados.Include(e => e.Area);
            return Ok(empleados);
        }

        [HttpPost]
        public IActionResult Post(Empleado empleado)
        {
            _context.Empleados.Add(empleado);
            _context.SaveChanges();
            return Ok(empleado);
        }
    }
}