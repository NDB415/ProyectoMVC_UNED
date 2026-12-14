using System.Runtime.Caching;

namespace Proyecto1MVC.Models
{
    public class MaquinariaInventario
    {
        private ObjectCache cache = MemoryCache.Default;
        private string cacheKey = "ListaMaquinaria";

        public int Id { get; set; }
        public string Descripcion { get; set; }
        public string tipo { get; set; }
        public int HorasUsoActuales { get; set; }
        public int HorasUsoMaximoDia { get; set; }
        public int HorasUsoMantenimiento { get; set; }

  
        public List<MaquinariaInventario> ObtenerMaquinaria()
        {
            if (cache[cacheKey] == null)
            {
                cache[cacheKey] = new List<MaquinariaInventario>();  
            }
            return (List<MaquinariaInventario>)cache[cacheKey];
        }
        

            
    public void AgregarMaquinaria(MaquinariaInventario maquinaria)
        {
            var listaMaquinaria = ObtenerMaquinaria();
            maquinaria.Id = listaMaquinaria.Count + 1;  
            listaMaquinaria.Add(maquinaria);
            cache[cacheKey] = listaMaquinaria;
        }

        
        public void EditarMaquinaria(MaquinariaInventario maquinariaActualizada)
        {
            var listaMaquinaria = ObtenerMaquinaria();
            var maquinaria = listaMaquinaria.FirstOrDefault(m => m.Id == maquinariaActualizada.Id);

            if (maquinaria != null)
            {
                maquinaria.Descripcion = maquinariaActualizada.Descripcion;
                maquinaria.tipo = maquinariaActualizada.tipo;
                maquinaria.HorasUsoActuales = maquinariaActualizada.HorasUsoActuales;
                maquinaria.HorasUsoMaximoDia = maquinariaActualizada.HorasUsoMaximoDia;
                maquinaria.HorasUsoMantenimiento = maquinariaActualizada.HorasUsoMantenimiento;

                cache[cacheKey] = listaMaquinaria;
            }
        }

        
        public void EliminarMaquinaria(int id)
        {
            var listaMaquinaria = ObtenerMaquinaria();
            var maquinaria = listaMaquinaria.FirstOrDefault(m => m.Id == id);
            if (maquinaria != null)
            {
                listaMaquinaria.Remove(maquinaria);
                cache[cacheKey] = listaMaquinaria;
            }
        }

        
        public MaquinariaInventario BuscarMaquinariaPorId(int id)
        {
            var listaMaquinaria = ObtenerMaquinaria();
            return listaMaquinaria.FirstOrDefault(m => m.Id == id);
        }


    }
}
