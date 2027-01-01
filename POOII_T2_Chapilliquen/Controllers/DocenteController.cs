using Microsoft.AspNetCore.Mvc;
using POOII_T2_Chapilliquen.BE;
using POOII_T2_Chapilliquen.BL;

namespace POOII_T2_Chapilliquen.Controllers
{
    public class DocenteController : Controller
    {
        private readonly DocenteBL _docenteBL;

        public DocenteController(DocenteBL docenteBL)
        {
            _docenteBL = docenteBL;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _docenteBL.ListarAsync());
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Docente docente)
        {
            if (ModelState.IsValid)
            {
                await _docenteBL.CrearAsync(docente);
                return RedirectToAction(nameof(Index));
            }

            return View(docente);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var docente = await _docenteBL.ObtenerAsync(id);
            return docente == null ? NotFound() : View(docente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Docente docente)
        {
            if (ModelState.IsValid)
            {
                await _docenteBL.ActualizarAsync(docente);
                return RedirectToAction(nameof(Index));
            }

            return View(docente);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var docente = await _docenteBL.ObtenerAsync(id);
            return docente == null ? NotFound() : View(docente);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmado(int id)
        {
            await _docenteBL.EliminarAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
