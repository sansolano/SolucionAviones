using System.ComponentModel.DataAnnotations;

namespace Aviones.API.Models
{
    public class Avion
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Modelo { get; set; }

        [Required]
        public int Estado { get; set; }
    }
}
