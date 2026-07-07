using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RegistroVehicular.Data;

namespace RegistroVehicular.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly VehiculoRepositorio _vehiculoRepositorio;
        private readonly PropietarioRepositorio _propietarioRepositorio;

        public HomeController(VehiculoRepositorio vehiculoRepositorio, PropietarioRepositorio propietarioRepositorio)
        {
            _vehiculoRepositorio = vehiculoRepositorio;
            _propietarioRepositorio = propietarioRepositorio;
        }

        public IActionResult Index()
        {
            var vehiculos = _vehiculoRepositorio.ObtenerTodos();

            ViewBag.TotalVehiculos = vehiculos.Count;
            ViewBag.TotalPropietarios = _propietarioRepositorio.ObtenerTodos().Count;
            ViewBag.VehiculosActivos = vehiculos.Count(v => v.Estado == Models.EstadoVehiculo.Activo);
            ViewBag.VehiculosRobados = vehiculos.Count(v => v.Estado == Models.EstadoVehiculo.Robado);

            return View();
        }
    }
}
