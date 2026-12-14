using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Proyecto1MVC.Models;

namespace Proyecto1MVC.Controllers
{
    public class MaquinariaInventarioController : Controller
    {

        private MaquinariaInventario maquinariaInventario = new MaquinariaInventario();

        // GET: MaquinariaInventarioController
        public ActionResult Index()
        {
            var maquinaria = maquinariaInventario.ObtenerMaquinaria();
            return View(maquinaria);
        }

        // GET: MaquinariaInventarioController/Details/5
        public ActionResult Details(int id)
        {
            var empleados = maquinariaInventario.ObtenerMaquinaria();
            var empleado = empleados.FirstOrDefault(e => e.Id == id);

            if (empleado == null)
            {
                ViewBag.Message = $"Empleado con ID {id} no encontrado.";
                return View();
            }

            return View(empleado);
        }

        // GET: MaquinariaInventarioController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MaquinariaInventarioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MaquinariaInventario nuevaMaquinaria)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    maquinariaInventario.AgregarMaquinaria(nuevaMaquinaria);
                    return RedirectToAction("Index");
                }
                return View(nuevaMaquinaria);
            }
            catch
            {
                return View();
            }
        }

        // GET: MaquinariaInventarioController/Edit/5
        public ActionResult Edit(int id)
        {
            var maquinaria = maquinariaInventario.BuscarMaquinariaPorId(id);
            if (maquinaria == null)
            {
                //return HttpNotFound();
            }
            return View(maquinaria);
        }

        // POST: MaquinariaInventarioController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MaquinariaInventario maquinariaActualizada)
        {
            try
            {
                maquinariaInventario.EditarMaquinaria(maquinariaActualizada);
                return RedirectToAction("Index");
            }
            catch
            {
                return View(maquinariaInventario);
            }
        }

        // GET: MaquinariaInventarioController/Delete/5
        public ActionResult Delete(int id)
        {
            var cliente = maquinariaInventario.ObtenerMaquinaria().FirstOrDefault(c => c.Id == id);
            return View(cliente);
        }

        // POST: MaquinariaInventarioController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(MaquinariaInventario maquinariaI)
        {
            try
            {
                if (maquinariaI.Id > 0) // Verificar si el Id es válido
                {
                    // Usar el método para eliminar la maquinaria por su Id
                    maquinariaInventario.EliminarMaquinaria(maquinariaI.Id);

                    // Redirigir al índice después de eliminar
                    return RedirectToAction("Index");
                }
                else
                {
                    // Manejar el caso en que el Id no sea válido
                    ModelState.AddModelError("", "No se puede eliminar: la identificación no es válida.");
                    return View(maquinariaI);
                }
            }
            catch
            {
                return View(maquinariaI);
            }
        }
    }
}
