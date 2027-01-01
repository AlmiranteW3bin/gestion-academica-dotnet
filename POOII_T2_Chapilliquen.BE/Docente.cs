using System.ComponentModel.DataAnnotations;

namespace POOII_T2_Chapilliquen.BE
{
    public class Docente
    {
        [Key]
        public int IdDocente { get; set; }

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public string Apellido { get; set; } = string.Empty;

        public string? Correo { get; set; }
        public string? Telefono { get; set; }
    }
}
