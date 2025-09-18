using appRestaurante.Data;
using appRestaurante.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace appRestaurante.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var reserva = new Reserva();
            ViewBag.Mesas = await _context.Mesas.ToListAsync();
            return View(reserva);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            ViewBag.Mesas = await _context.Mesas.ToListAsync();
            return View(new Reserva());
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Reserva reserva, string Fecha, string Hora)
        {
            // Combina fecha y hora
            if (!string.IsNullOrEmpty(Fecha) && !string.IsNullOrEmpty(Hora))
            {
                var fechaHoraStr = $"{Fecha} {Hora}";
                if (DateTime.TryParse(fechaHoraStr, out DateTime fechaHora))
                {
                    reserva.FechaHora = fechaHora;
                }
                else
                {
                    ModelState.AddModelError("FechaHora", "Fecha y hora inválidas.");
                    ViewBag.Mesas = await _context.Mesas.ToListAsync();
                    return View(reserva);
                }
            }

            // Buscar cliente por correo
            var clientevar = await _context.Clientes
                .FirstOrDefaultAsync(c => c.Correo == reserva.Cliente.Correo);

            if (clientevar == null)
            {
                clientevar = new Cliente
                {
                    Nombre = reserva.Cliente.Nombre,
                    Correo = reserva.Cliente.Correo,
                    Telefono = reserva.Cliente.Telefono
                };
                _context.Clientes.Add(clientevar);
                await _context.SaveChangesAsync();
            }

            // Configurar reserva
            reserva.IdCliente = clientevar.IdCliente;
            reserva.Cliente = null; // evitar duplicado
            reserva.Estado = "reservado sin pago";

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
