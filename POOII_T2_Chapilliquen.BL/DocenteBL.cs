using Microsoft.EntityFrameworkCore;
using POOII_T2_Chapilliquen.BE;
using POOII_T2_Chapilliquen.DAL;

namespace POOII_T2_Chapilliquen.BL
{
    public class DocenteBL
    {
        private readonly InstitucionContext _context;

        public DocenteBL(InstitucionContext context) => _context = context;

        public Task<List<Docente>> ListarAsync() => _context.Docentes.ToListAsync();

        public Task<Docente?> ObtenerAsync(int id) => _context.Docentes.FindAsync(id).AsTask();

        public async Task CrearAsync(Docente docente)
        {
            _context.Docentes.Add(docente);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Docente docente)
        {
            _context.Docentes.Update(docente);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var docente = await ObtenerAsync(id);
            if (docente != null)
            {
                _context.Docentes.Remove(docente);
                await _context.SaveChangesAsync();
            }
        }
    }
}
