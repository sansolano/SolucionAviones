using Microsoft.AspNetCore.Mvc;
using Aviones.Web.Services;
using Aviones.Web.Models;

namespace Aviones.Web.Controllers
{
    public class AvionesController : Controller
    {
        private readonly AvionService _service;

        public AvionesController(AvionService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _service.GetAll();
            return View(lista);
        }

        public async Task<IActionResult> Details(int id)
        {
            var avion = await _service.GetById(id);

            if (avion == null)
                return NotFound();

            return View(avion);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(AvionViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.Estado = 1; // Siempre inicia activo

            await _service.Create(model);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var avion = await _service.GetById(id);

            if (avion == null)
                return NotFound();

            return View(avion);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(AvionViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _service.Update(model);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Activos()
        {
            var lista = await _service.GetActivos();
            return View(lista);
        }

        public async Task<IActionResult> Inactivos()
        {
            var lista = await _service.GetInactivos();
            return View(lista);
        }

        public async Task<IActionResult> Inactivar(int id)
        {
            await _service.Inactivar(id);
            return RedirectToAction(nameof(Activos));
        }

        public async Task<IActionResult> Activar(int id)
        {
            await _service.Activar(id);
            return RedirectToAction(nameof(Inactivos));
        }
    }
}
