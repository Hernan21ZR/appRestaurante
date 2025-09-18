using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace appRestaurante.Models
{
    public class Empleado
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdEmpleado { get; set; }

        [Required, StringLength(50)]
        public string Nombre { get; set; }

        [Required, StringLength(60)]
        public string Correo { get; set; }

        [Required, StringLength(100)] // Para contraseñas, en producción usar hashing
        public string Contrasena { get; set; }

        [Required, StringLength(9)]
        public string Telefono { get; set; }
    }
}
