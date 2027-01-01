using Microsoft.EntityFrameworkCore;
using POOII_T2_Chapilliquen.BE;

namespace POOII_T2_Chapilliquen.DAL
{
    public class InstitucionContext : DbContext
    {
        public InstitucionContext(DbContextOptions<InstitucionContext> options)
            : base(options)
        {
        }

        public DbSet<Curso> Cursos { get; set; } = null!;
        public DbSet<Docente> Docentes { get; set; } = null!;
        public DbSet<Alumno> Alumnos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Alumno>()
                .HasOne(a => a.Curso)
                .WithMany(c => c.Alumnos)
                .HasForeignKey(a => a.IdCurso)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
