using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace appRestaurante.Models
{
    public class Orden
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrdenId { get; set; }

        public DateTime FechaHoraOrden { get; set; }

        public decimal Total { get; set; }

        public int IdReserva { get; set; }
        public Reserva Reserva { get; set; }
    }
}
