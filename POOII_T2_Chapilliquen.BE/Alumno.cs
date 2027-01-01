using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POOII_T2_Chapilliquen.BE
{
    public class Alumno
    {
        [Key]
        public int IdAlumno { get; set; }

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public string Apellido { get; set; } = string.Empty;

        public int Edad { get; set; }
        public string? Correo { get; set; }
        public int IdCurso { get; set; }

        [ForeignKey("IdCurso")]
        public Curso? Curso { get; set; }
    }
}
