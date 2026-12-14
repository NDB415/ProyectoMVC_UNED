using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Proyecto1MVC.Models;

namespace Proyecto1MVC.Controllers
{
    public class EmpleadosController : Controller
    {
        public static IList<Empleados> listadeempleados = new List<Empleados>();
        private Empleados empleadoService = new Empleados();

        // GET: EmpleadosController
        public ActionResult Index()
        {

            var empleados = empleadoService.ObtenerEmpleados();
            return View(empleados);

        }

        // GET: EmpleadosController/Details/5
        public ActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                ViewBag.Message = "Por favor ingrese un ID.";
                return View();
            }

            var empleados = empleadoService.ObtenerEmpleados();
            var empleado = empleados.FirstOrDefault(e => e.Cedula == id);

            if (empleado == null)
            {
                ViewBag.Message = $"Empleado con ID {id} no encontrado.";
                return View();
            }

            return View(empleado);
        }

        // GET: EmpleadosController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: EmpleadosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Empleados empleado)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    empleadoService.AgregarEmpleado(empleado);
                    return RedirectToAction("Index");
                }

                return View(empleado);
            }
            catch
            {
                return View();
            }
        }

        // GET: EmpleadosController/Edit/5
        public ActionResult Edit(string id)
        {
            var empleados = empleadoService.ObtenerEmpleados();
            var empleado = empleados.Find(e => e.Cedula == id);

            return View(empleado);
        }

        // POST: EmpleadosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Empleados empleadoActualizado)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    empleadoService.EditarEmpleado(empleadoActualizado);
                    return RedirectToAction("Index");
                }

                return View(empleadoActualizado);


            }
            catch
            {
                return View();
            }
        }

        // GET: EmpleadosController/Delete/5
        public ActionResult Delete(string id)
        {
            var empleados = empleadoService.ObtenerEmpleados();
            var empleado = empleados.Find(e => e.Cedula == id);

            if (empleado == null)
            {
                //return HttpNotFound();
            }

            return View(empleado);
        }

        // POST: EmpleadosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(Empleados empleados)
        {
            try
            {
                if (!string.IsNullOrEmpty(empleados.Cedula))
                {
                    
                    empleadoService.EliminarEmpleado(empleados.Cedula);

                    
                    return RedirectToAction("Index");
                }
                else
                {
                    
                    ModelState.AddModelError("", "No se puede eliminar: la cédula no es válida.");
                    return View(empleados);
                }
            }
            catch
            {
                return View();
            }
        }
    }
}
