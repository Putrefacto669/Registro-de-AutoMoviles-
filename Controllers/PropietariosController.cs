using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RegistroVehicular.Data;
using RegistroVehicular.Models;

namespace RegistroVehicular.Controllers
{
    [Authorize]
    public class PropietariosController : Controller
    {
        private readonly PropietarioRepositorio _propietarioRepositorio;

        public PropietariosController(PropietarioRepositorio propietarioRepositorio)
        {
            _propietarioRepositorio = propietarioRepositorio;
        }

        public IActionResult Index()
        {
            return View(_propietarioRepositorio.ObtenerTodos());
        }

        public IActionResult Create() => View(new Propietario());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Propietario propietario)
        {
            if (!ModelState.IsValid) return View(propietario);

            _propietarioRepositorio.Agregar(propietario);
            TempData["Mensaje"] = "Propietario registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var propietario = _propietarioRepositorio.ObtenerPorId(id);
            if (propietario is null) return NotFound();
            return View(propietario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Propietario propietario)
        {
            if (!ModelState.IsValid) return View(propietario);

            _propietarioRepositorio.Actualizar(propietario);
            TempData["Mensaje"] = "Propietario actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _propietarioRepositorio.Eliminar(id);
            TempData["Mensaje"] = "Propietario eliminado.";
            return RedirectToAction(nameof(Index));
        }
    }
}
