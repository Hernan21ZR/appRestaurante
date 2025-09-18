using appRestaurante.Data;
using appRestaurante.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace appRestaurante.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservasController : Controller
    {
        private readonly AppDbContext _context;

        public ReservasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Reserva>>> GetReservas()
        {
            return await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Mesa)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Reserva>> GetReserva(int id)
        {
            var reserva = await _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Mesa)
                .FirstOrDefaultAsync(r => r.IdReserva == id);
            if (reserva == null) return NotFound();
            return reserva;
        }

        [HttpPost]
        public async Task<ActionResult<Reserva>> PostReserva(Reserva reserva)
        {
            // Busca si el cliente ya existe por correo
             var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.Correo == reserva.Cliente.Correo);

            if (cliente == null)
            {
                cliente = new Cliente
                {
                    Nombre = reserva.Cliente.Nombre,
                    Correo = reserva.Cliente.Correo,
                    Telefono = reserva.Cliente.Telefono
                };
                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();
            }

            reserva.IdCliente = cliente.IdCliente;
            reserva.Cliente = null; // Evita duplicar datos en JSON
            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetReserva), new { id = reserva.IdReserva }, reserva);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutReserva(int id, Reserva reserva)
        {
            if (id != reserva.IdReserva) return BadRequest();
            _context.Entry(reserva).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReserva(int id)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva == null) return NotFound();
            _context.Reservas.Remove(reserva);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        //private readonly AppDbContext _context;

        //public ReservasController(AppDbContext context)
        //{
        //    _context = context;
        //}

        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<Reserva>>> GetReservas()
        //{
        //    return await _context.Reservas.ToListAsync();
        //}

        //[HttpGet("{id}")]
        //public async Task<ActionResult<Reserva>> GetReserva(int id)
        //{
        //    var reserva = await _context.Reservas.FindAsync(id);
        //    if (reserva == null) return NotFound();
        //    return reserva;
        //}

        //[HttpPost]
        //public async Task<ActionResult<Reserva>> PostReserva(Reserva reserva)
        //{
        //    _context.Reservas.Add(reserva);
        //    await _context.SaveChangesAsync();
        //    return CreatedAtAction(nameof(GetReserva), new { id = reserva.IdReserva }, reserva);
        //}

        //[HttpPut("{id}")]
        //public async Task<IActionResult> PutReserva(int id, Reserva reserva)
        //{
        //    if (id != reserva.IdReserva) return BadRequest();
        //    _context.Entry(reserva).State = EntityState.Modified;
        //    await _context.SaveChangesAsync();
        //    return NoContent();
        //}

        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteReserva(int id)
        //{
        //    var reserva = await _context.Reservas.FindAsync(id);
        //    if (reserva == null) return NotFound();
        //    _context.Reservas.Remove(reserva);
        //    await _context.SaveChangesAsync();
        //    return NoContent();
        //}
    }
}
