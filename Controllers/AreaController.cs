using Microsoft.AspNetCore.Mvc;
using PayrollAPI.API.Data;
using PayrollAPI.API.Models;

namespace PayrollAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AreaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AreaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_context.Areas);

        [HttpPost]
        public IActionResult Post(Area area)
        {
            _context.Areas.Add(area);
            _context.SaveChanges();
            return Ok(area);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Area area)
        {
            var existing = _context.Areas.Find(id);
            if (existing == null) return NotFound();

            existing.Nombre = area.Nombre;
            _context.SaveChanges();

            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var area = _context.Areas.Find(id);
            if (area == null) return NotFound();

            _context.Areas.Remove(area);
            _context.SaveChanges();

            return Ok();
        }
    }
}