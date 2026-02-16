using System.ComponentModel.DataAnnotations;

namespace Aviones.Web.Models
{
    public class AvionViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El modelo es obligatorio")]
        public string Modelo { get; set; }

        public int Estado { get; set; }
    }
}
