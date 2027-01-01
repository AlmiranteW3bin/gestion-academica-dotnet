using Microsoft.EntityFrameworkCore;
using POOII_T2_Chapilliquen.BE;
using POOII_T2_Chapilliquen.DAL;

namespace POOII_T2_Chapilliquen.BL
{
    public class CursoBL
    {
        private readonly InstitucionContext _context;

        public CursoBL(InstitucionContext context) => _context = context;

        public Task<List<Curso>> ListarAsync() => _context.Cursos.ToListAsync();

        public Task<Curso?> ObtenerAsync(int id) => _context.Cursos.FindAsync(id).AsTask();

        public async Task CrearAsync(Curso curso)
        {
            _context.Cursos.Add(curso);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Curso curso)
        {
            _context.Cursos.Update(curso);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var curso = await ObtenerAsync(id);
            if (curso != null)
            {
                _context.Cursos.Remove(curso);
                await _context.SaveChangesAsync();
            }
        }
    }
}
