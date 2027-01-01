using Microsoft.EntityFrameworkCore;
using POOII_T2_Chapilliquen.BE;
using POOII_T2_Chapilliquen.DAL;

namespace POOII_T2_Chapilliquen.BL
{
    public class AlumnoBL
    {
        private readonly InstitucionContext _context;

        public AlumnoBL(InstitucionContext context) => _context = context;

        public Task<List<Alumno>> ListarAsync() =>
            _context.Alumnos.Include(a => a.Curso).ToListAsync();

        public Task<Alumno?> ObtenerAsync(int id) => _context.Alumnos.FindAsync(id).AsTask();

        public Task<List<Curso>> ListarCursosAsync() => _context.Cursos.ToListAsync();

        public async Task CrearAsync(Alumno alumno)
        {
            _context.Alumnos.Add(alumno);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Alumno alumno)
        {
            _context.Alumnos.Update(alumno);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var alumno = await ObtenerAsync(id);
            if (alumno != null)
            {
                _context.Alumnos.Remove(alumno);
                await _context.SaveChangesAsync();
            }
        }
    }
}
