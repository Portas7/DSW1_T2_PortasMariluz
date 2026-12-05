using Microsoft.AspNetCore.Mvc;
using DSW1_T2_PortasMariluz.Interfaces;
using DSW1_T2_PortasMariluz.Models;

namespace DSW1_T2_PortasMariluz.Controllers
{
    public class VehiculoController : Controller
    {
        private readonly IVehiculoRepositorio repositorio;

        public VehiculoController(IVehiculoRepositorio repositorio)
        {
            this.repositorio = repositorio;
        }

        private IEnumerable<Vehiculo> ListarVehiculos()
        {
            return repositorio.ListarVehiculos();
        }

        public IActionResult Index()
        {
            return View(ListarVehiculos());
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var vehiculo = repositorio.BuscarPorId(id);

            if (vehiculo == null)
            {
                return NotFound();
            }

            return View(vehiculo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(int id, Vehiculo vehiculo)
        {
            if (id != vehiculo.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(vehiculo);
            }

            try
            {
                int resultado = repositorio.ActualizarVehiculo(vehiculo);

                if (resultado > 0)
                {
                    TempData["Mensaje"] = "Vehículo actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "No se pudo actualizar el vehículo.");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Ocurrió un error al actualizar el vehículo.");
            }

            return View(vehiculo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            try
            {
                int resultado = repositorio.EliminarVehiculo(id);

                if (resultado > 0)
                {
                    TempData["Mensaje"] = "Vehículo eliminado correctamente.";
                }
                else
                {
                    TempData["Error"] = "No se encontró el vehículo.";
                }
            }
            catch (Exception)
            {
                TempData["Error"] = "No se pudo eliminar el vehículo.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Vehiculo vehiculo)
        {
            if (!ModelState.IsValid)
            {
                return View(vehiculo);
            }

            try
            {
                int resultado = repositorio.RegistrarVehiculo(vehiculo);

                if (resultado > 0)
                {
                    TempData["Mensaje"] = "Vehículo registrado correctamente.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "No se pudo registrar el vehículo.");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Ocurrió un error al registrar el vehículo.");
            }

            return View(vehiculo);
        }


    }

}