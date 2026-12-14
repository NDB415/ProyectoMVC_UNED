using Microsoft.Extensions.Caching.Memory;
using System.Runtime.Caching;

namespace Proyecto1MVC.Models
{
    public class Empleados
    {
        private ObjectCache cache = System.Runtime.Caching.MemoryCache.Default;
        private string cacheKey = "ListaEmpleados";

        public string Cedula { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Lateralidad { get; set; }
        public DateTime FechaIngreso { get; set; }
        public double SalarioPorHora { get; set; }

        
        public List<Empleados> ObtenerEmpleados()
        {
            if (cache[cacheKey] == null)
            {
                cache[cacheKey] = new List<Empleados>();  
            }
            return (List<Empleados>)cache[cacheKey];
        }

        
        public void AgregarEmpleado(Empleados empleado)
        {
            var empleados = ObtenerEmpleados();
            empleados.Add(empleado);
            cache[cacheKey] = empleados;
        }

        
        public void EditarEmpleado(Empleados empleadoActualizado)
        {
            var empleados = ObtenerEmpleados();
            var empleado = empleados.Find(e => e.Cedula == empleadoActualizado.Cedula);

            if (empleado != null)
            {
                empleado.FechaNacimiento = empleadoActualizado.FechaNacimiento;
                empleado.Lateralidad = empleadoActualizado.Lateralidad;
                empleado.FechaIngreso = empleadoActualizado.FechaIngreso;
                empleado.SalarioPorHora = empleadoActualizado.SalarioPorHora;

                cache[cacheKey] = empleados;
            }
        }

        
        public void EliminarEmpleado(string cedula)
        {
            var empleados = ObtenerEmpleados();
            var empleado = empleados.Find(e => e.Cedula == cedula);
            if (empleado != null)
            {
                empleados.Remove(empleado);
                cache[cacheKey] = empleados;
            }
        }

    }
}
