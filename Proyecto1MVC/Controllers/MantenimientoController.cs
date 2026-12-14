using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Proyecto1MVC.Models;
using System.Runtime.Caching;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Proyecto1MVC.Controllers
{
    public class MantenimientoController : Controller
    {
        private Clientes clienteModel = new Clientes();
        private static List<Mantenimiento> mantenimientos = new List<Mantenimiento>();
        private ObjectCache cache = System.Runtime.Caching.MemoryCache.Default;
        private string cacheKey = "ListaMantenimientos";
        private Clientes clientesM = new Clientes(); 

        
        private List<Mantenimiento> ObtenerMantenimientos()
        {
            if (cache[cacheKey] == null)
            {
                cache[cacheKey] = new List<Mantenimiento>(); 
            }
            return (List<Mantenimiento>)cache[cacheKey];
        }

        // GET: MantenimientoController
        public ActionResult Index()
        {
            var mantenimientos = ObtenerMantenimientos();

            
            foreach (var mantenimiento in mantenimientos)
            {
                
                mantenimiento.ActualizarDatosMantenimiento(clientesM.ObtenerClientes());
            }

            return View(mantenimientos);
        }

        // GET: MantenimientoController/Details/5
        public ActionResult Details(int id)
        {
            if (id <= 0)
            {
                ViewBag.Message = "Por favor ingrese un ID válido.";
                return View();
            }

            var mantenimientos = ObtenerMantenimientos();
            var mantenimiento = mantenimientos.FirstOrDefault(e => e.Id == id);

            if (mantenimiento == null)
            {
                ViewBag.Message = $"Mantenimiento con ID {id} no encontrado.";
                return View();
            }

            
            mantenimiento.ActualizarDatosMantenimiento(clientesM.ObtenerClientes());
  
            ViewBag.DiasSinChapia = mantenimiento.DiasSinChapia;
            ViewBag.ProximaChapia = mantenimiento.ProximaChapia;
            ViewBag.CostoTotal = mantenimiento.CostoTotal;
            ViewBag.CostoSinIVA = mantenimiento.CostoSinIVA;
            ViewBag.IVA = mantenimiento.IVA;

            return View(mantenimiento);

        }

        // GET: MantenimientoController/Create
        public ActionResult Create()
        {
            /* Comentado por si ha posibles errores con la nueva implementacion
            var clientes = clientesModel.ObtenerClientes(); 
            ViewBag.Clientes = clientes;
            return View();
            */
            var clientes = clienteModel.ObtenerClientes() ?? new List<Clientes>();
            ViewBag.Clientes = new SelectList(clientes, "Identificacion", "NombreCompleto");
            return View();
        }

        // POST: MantenimientoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Mantenimiento mantenimiento)
        {/* Comentado por si ha posibles errores con la nueva implementacion
            try
            {
                
                if (ModelState.IsValid)
                {
                    var mantenimientos = ObtenerMantenimientos();
                    // Validar que el cliente no tenga otro mantenimiento
                    if (mantenimientos.Any(m => m.ClienteId == mantenimiento.ClienteId))
                    {
                        ModelState.AddModelError("", "El cliente ya tiene un mantenimiento registrado.");
                        return View(mantenimiento);
                    }

                    mantenimiento.CalcularDiasSinChapia();
                    mantenimiento.CalcularProximaChapia(mantenimiento.Preferencia);
                    mantenimientos.Add(mantenimiento);
                    cache[cacheKey] = mantenimientos;

                    return RedirectToAction("Index");
                }
                return View(mantenimiento);
            }
            catch
            {
                return View();
            }
                */
            try
            {
                if (ModelState.IsValid)
                {
                    var mantenimientos = ObtenerMantenimientos();

                    if (mantenimientos.Any(m => m.ClienteId == mantenimiento.ClienteId))
                    {
                        ModelState.AddModelError("", "El cliente ya tiene un registro.");
                        return View(mantenimiento);
                    }

                    mantenimiento.ActualizarDatosMantenimiento(clientesM.ObtenerClientes());
                    mantenimientos.Add(mantenimiento);
                    cache[cacheKey] = mantenimientos;

                    return RedirectToAction("Index");
                }
                return View(mantenimiento);
            }
            catch
            {
                return View();
            }
        }

        // GET: MantenimientoController/Edit/5
        public ActionResult Edit(int id)
        {
            var mantenimiento = ObtenerMantenimientos().FirstOrDefault(m => m.Id == id);
            var clientes = clientesM.ObtenerClientes();
            ViewBag.Clientes = new SelectList(clientes, "Identificacion", "NombreCompleto");
            return View(mantenimiento);
        }

        // POST: MantenimientoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Mantenimiento editarmantenimiento)
        {
            try
            {
                var mantenimientos = ObtenerMantenimientos();
                var mantenimiento = mantenimientos.FirstOrDefault(m => m.Id == editarmantenimiento.Id);

                if (mantenimiento != null)
                {
                    
                    mantenimiento.ActualizarPropiedades(editarmantenimiento);

                    
                    cache[cacheKey] = mantenimientos;
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View(editarmantenimiento);
            }
        }

        // GET: MantenimientoController/Delete/5
        public ActionResult Delete(int id)
        {
            var mantenimiento = ObtenerMantenimientos().FirstOrDefault(m => m.Id == id);
            return View(mantenimiento);
        }

        // POST: MantenimientoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                var mantenimientos = ObtenerMantenimientos();
                var mantenimiento = mantenimientos.FirstOrDefault(m => m.Id == id);

                if (mantenimiento != null)
                {
                    mantenimientos.Remove(mantenimiento);
                    cache[cacheKey] = mantenimientos;
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
