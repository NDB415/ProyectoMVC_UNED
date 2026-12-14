using Microsoft.Extensions.Caching.Memory;
using System.Runtime.Caching;

namespace Proyecto1MVC.Models
{
    public class Clientes
    {

        private ObjectCache cache = System.Runtime.Caching.MemoryCache.Default;
        private string cacheKey = "ListaClientes";

        public string Identificacion { get; set; }
        public string NombreCompleto { get; set; } 
        public string Provincia { get; set; }
        public string Canton { get; set; }
        public string Distrito { get; set; }
        public string DireccionExacta { get; set; }
        public string PreferenciaInvierno { get; set; } 
        public string PreferenciaVerano { get; set; }

        
        public List<Clientes> ObtenerClientes()
        {
            if (cache[cacheKey] == null)
            {
                cache[cacheKey] = new List<Clientes>();  
            }
            return (List<Clientes>)cache[cacheKey];
        }

        
        public void AgregarCliente(Clientes cliente)
        {
            var clientes = ObtenerClientes();
            clientes.Add(cliente);
            cache[cacheKey] = clientes;
        }

        public void EditarCliente(Clientes clienteActualizado)
        {
            var clientes = ObtenerClientes();
            var cliente = clientes.Find(c => c.Identificacion == clienteActualizado.Identificacion);

            if (cliente != null)
            {
                cliente.NombreCompleto = clienteActualizado.NombreCompleto;
                cliente.Provincia = clienteActualizado.Provincia;
                cliente.Canton = clienteActualizado.Canton;
                cliente.Distrito = clienteActualizado.Distrito;
                cliente.DireccionExacta = clienteActualizado.DireccionExacta;
                cliente.PreferenciaInvierno = clienteActualizado.PreferenciaInvierno;
                cliente.PreferenciaVerano = clienteActualizado.PreferenciaVerano;

                cache[cacheKey] = clientes;
            }
        }

        
        public void EliminarCliente(string identificacion)
        {
            var clientes = ObtenerClientes();
            var cliente = clientes.Find(c => c.Identificacion == identificacion);

            if (cliente != null)
            {
                clientes.Remove(cliente);
                cache[cacheKey] = clientes;
            }
        }


    }
}
