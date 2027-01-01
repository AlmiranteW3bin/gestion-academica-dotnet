using System.ComponentModel.DataAnnotations;

namespace POOII_T2_Chapilliquen.BE
{
    public class Curso
    {
        [Key]
        public int IdCurso { get; set; }

        [Required]
        public string Nombre { get; set; } = string.Empty;

        public int Creditos { get; set; }
        public int Ciclo { get; set; }

        public ICollection<Alumno>? Alumnos { get; set; }
    }
}
