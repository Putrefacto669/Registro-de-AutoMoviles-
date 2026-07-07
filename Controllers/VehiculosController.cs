using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RegistroVehicular.Data;
using RegistroVehicular.Models;
using RegistroVehicular.Services;

namespace RegistroVehicular.Controllers
{
    [Authorize]
    public class VehiculosController : Controller
    {
        private readonly VehiculoRepositorio _vehiculoRepositorio;
        private readonly PropietarioRepositorio _propietarioRepositorio;
        private readonly ReporteService _reporteService;

        public VehiculosController(
            VehiculoRepositorio vehiculoRepositorio,
            PropietarioRepositorio propietarioRepositorio,
            ReporteService reporteService)
        {
            _vehiculoRepositorio = vehiculoRepositorio;
            _propietarioRepositorio = propietarioRepositorio;
            _reporteService = reporteService;
        }

        public IActionResult Index(string? filtro)
        {
            ViewBag.Filtro = filtro;
            var lista = string.IsNullOrWhiteSpace(filtro)
                ? _vehiculoRepositorio.ObtenerTodos()
                : _vehiculoRepositorio.Buscar(filtro);

            return View(lista);
        }

        public IActionResult Details(int id)
        {
            var vehiculo = _vehiculoRepositorio.ObtenerPorId(id);
            if (vehiculo is null) return NotFound();
            return View(vehiculo);
        }

        public IActionResult Create()
        {
            CargarPropietarios();
            return View(new Vehiculo());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Vehiculo vehiculo)
        {
            if (!ModelState.IsValid)
            {
                CargarPropietarios();
                return View(vehiculo);
            }

            _vehiculoRepositorio.Agregar(vehiculo);
            TempData["Mensaje"] = "Vehículo registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var vehiculo = _vehiculoRepositorio.ObtenerPorId(id);
            if (vehiculo is null) return NotFound();

            CargarPropietarios();
            return View(vehiculo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Vehiculo vehiculo)
        {
            if (!ModelState.IsValid)
            {
                CargarPropietarios();
                return View(vehiculo);
            }

            _vehiculoRepositorio.Actualizar(vehiculo);
            TempData["Mensaje"] = "Vehículo actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _vehiculoRepositorio.Eliminar(id);
            TempData["Mensaje"] = "Vehículo eliminado.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Descarga el listado actual de vehículos como PDF.
        /// </summary>
        public IActionResult ExportarPdf(string? filtro)
        {
            var lista = string.IsNullOrWhiteSpace(filtro)
                ? _vehiculoRepositorio.ObtenerTodos()
                : _vehiculoRepositorio.Buscar(filtro);

            var pdfBytes = _reporteService.GenerarPdfVehiculos(lista);
            return File(pdfBytes, "application/pdf", $"Reporte_Vehiculos_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
        }

        /// <summary>
        /// Descarga el listado actual de vehículos como Excel.
        /// </summary>
        public IActionResult ExportarExcel(string? filtro)
        {
            var lista = string.IsNullOrWhiteSpace(filtro)
                ? _vehiculoRepositorio.ObtenerTodos()
                : _vehiculoRepositorio.Buscar(filtro);

            var excelBytes = _reporteService.GenerarExcelVehiculos(lista);
            return File(excelBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Reporte_Vehiculos_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
        }

        private void CargarPropietarios()
        {
            ViewBag.Propietarios = _propietarioRepositorio.ObtenerTodos();
        }
    }
}
