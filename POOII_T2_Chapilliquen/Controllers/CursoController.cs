using Microsoft.AspNetCore.Mvc;
using POOII_T2_Chapilliquen.BE;
using POOII_T2_Chapilliquen.BL;

namespace POOII_T2_Chapilliquen.Controllers
{
    public class CursoController : Controller
    {
        private readonly CursoBL _cursoBL;

        public CursoController(CursoBL cursoBL)
        {
            _cursoBL = cursoBL;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _cursoBL.ListarAsync());
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Curso curso)
        {
            if (ModelState.IsValid)
            {
                await _cursoBL.CrearAsync(curso);
                return RedirectToAction(nameof(Index));
            }

            return View(curso);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var curso = await _cursoBL.ObtenerAsync(id);
            return curso == null ? NotFound() : View(curso);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Curso curso)
        {
            if (ModelState.IsValid)
            {
                await _cursoBL.ActualizarAsync(curso);
                return RedirectToAction(nameof(Index));
            }

            return View(curso);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var curso = await _cursoBL.ObtenerAsync(id);
            return curso == null ? NotFound() : View(curso);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmado(int id)
        {
            await _cursoBL.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
