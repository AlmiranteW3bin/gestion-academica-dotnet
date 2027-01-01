using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using POOII_T2_Chapilliquen.BE;
using POOII_T2_Chapilliquen.BL;

namespace POOII_T2_Chapilliquen.Controllers
{
    public class AlumnoController : Controller
    {
        private readonly AlumnoBL _alumnoBL;

        public AlumnoController(AlumnoBL alumnoBL)
        {
            _alumnoBL = alumnoBL;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _alumnoBL.ListarAsync());
        }

        public async Task<IActionResult> Create()
        {
            await CargarCursos();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Alumno alumno)
        {
            if (ModelState.IsValid)
            {
                await _alumnoBL.CrearAsync(alumno);
                return RedirectToAction(nameof(Index));
            }

            await CargarCursos(alumno.IdCurso);
            return View(alumno);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var alumno = await _alumnoBL.ObtenerAsync(id);
            if (alumno == null)
                return NotFound();

            await CargarCursos(alumno.IdCurso);
            return View(alumno);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Alumno alumno)
        {
            if (ModelState.IsValid)
            {
                await _alumnoBL.ActualizarAsync(alumno);
                return RedirectToAction(nameof(Index));
            }

            await CargarCursos(alumno.IdCurso);
            return View(alumno);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var alumno = (await _alumnoBL.ListarAsync())
                .FirstOrDefault(a => a.IdAlumno == id);

            return alumno == null ? NotFound() : View(alumno);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmado(int id)
        {
            await _alumnoBL.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task CargarCursos(int? cursoSeleccionado = null)
        {
            var cursos = await _alumnoBL.ListarCursosAsync();
            ViewBag.Cursos = new SelectList(cursos, "IdCurso", "Nombre", cursoSeleccionado);
        }
    }
}
