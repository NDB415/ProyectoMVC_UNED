using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Proyecto1MVC.Models;

namespace Proyecto1MVC.Controllers
{
    public class ClientesController : Controller
    {
        private static List<Clientes> clientes = new List<Clientes>();
        private Clientes clientesM = new Clientes();

        // GET: ClientesController
        public ActionResult Index()
        {
            var clientes = clientesM.ObtenerClientes();
            return View(clientes);
        }

        // GET: ClientesController/Details/5
        public ActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                ViewBag.Message = "Por favor ingrese un ID.";
                return View();
            }

            var empleados = clientesM.ObtenerClientes();
            var empleado = empleados.FirstOrDefault(e => e.Identificacion == id);

            if (empleado == null)
            {
                ViewBag.Message = $"Cliente con ID {id} no encontrado.";
                return View();
            }

            return View(empleado);
        }

        // GET: ClientesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ClientesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Clientes cliente)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    clientesM.AgregarCliente(cliente);
                    return RedirectToAction("Index");
                }
                return View(cliente);

            }
            catch
            {
                return View();
            }
        }

        // GET: ClientesController/Edit/5
        public ActionResult Edit(string id)
        {
            var cliente = clientesM.ObtenerClientes().FirstOrDefault(c => c.Identificacion == id);
            return View(cliente);
        }

        // POST: ClientesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Clientes clienteActualizado, string identificacionOriginal)
        {
            try
            {
                clientesM.EditarCliente(clienteActualizado);
                return RedirectToAction("Index");
            }
            catch
            {
                return View(clienteActualizado);
            }
        }

        // GET: ClientesController/Delete/5
        public ActionResult Delete(string id)
        {
            var cliente = clientesM.ObtenerClientes().FirstOrDefault(c => c.Identificacion == id);
            return View(cliente);
        }

        // POST: ClientesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(Clientes cliente)
        {
            try
            {
                if (!string.IsNullOrEmpty(cliente.Identificacion))
                {
                    // Usar el método para eliminar el cliente por su identificación
                    clientesM.EliminarCliente(cliente.Identificacion);

                    // Redirigir al índice después de eliminar
                    return RedirectToAction("Index");
                }
                else
                {
                    // Manejar el caso en que la identificación sea nula o vacía
                    ModelState.AddModelError("", "No se puede eliminar: la identificación no es válida.");
                    return View(cliente);
                }
            }
            catch
            {
                return View(cliente);
            }
        }
    }
}
