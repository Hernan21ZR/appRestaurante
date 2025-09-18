using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace appRestaurante.Models
{
    public class Cliente
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCliente { get; set; }

        [Required, StringLength(120)]
        public string Nombre { get; set; }

        [Required, StringLength(60)]
        public string Correo { get; set; }

        [Required, StringLength(9)]
        public string Telefono { get; set; }

        public ICollection<Reserva> Reservas { get; set; }
    }
}
