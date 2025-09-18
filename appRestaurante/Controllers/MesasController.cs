using appRestaurante.Data;
using appRestaurante.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace appRestaurante.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MesasController : Controller
    {
        private readonly AppDbContext _context;

        public MesasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Mesa>>> GetMesas()
        {
            return await _context.Mesas.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Mesa>> GetMesa(int id)
        {
            var mesa = await _context.Mesas.FindAsync(id);
            if (mesa == null) return NotFound();
            return mesa;
        }

        [HttpPost("crear-mesas-iniciales")]
        public async Task<ActionResult<Mesa>> PostMesa(Mesa mesa)
        {
            var mesas = new List<Mesa>
             {
                 new Mesa { Numero = 1, Estado = "libre", /*Capacidad = 4*/ },
                 new Mesa { Numero = 2, Estado = "libre" },
                 new Mesa { Numero = 3, Estado = "libre" }
            };

            _context.Mesas.AddRange(mesas);
            await _context.SaveChangesAsync();

            return Ok(mesas);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutMesa(int id, Mesa mesa)
        {
            if (id != mesa.IdMesa) return BadRequest();
            _context.Entry(mesa).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMesa(int id)
        {
            var mesa = await _context.Mesas.FindAsync(id);
            if (mesa == null) return NotFound();
            _context.Mesas.Remove(mesa);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
