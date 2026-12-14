namespace Proyecto1MVC.Models
{
    public class Mantenimiento
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime FechaEjecutado { get; set; }
        public DateTime FechaAgendado { get; set; }
        public double AreaPropiedadM2 { get; set; }
        public double AreaCercaVivaM2 { get; set; }
        public string Preferencia { get; set; } 
        public string TipoZacate { get; set; }
        public bool ProductoAplicado { get; set; }
        public string ProductoAplicadoNombre { get; set; }
        public double CostoChapiaPorM2 { get; set; }
        public double CostoAplicacionPorM2 { get; set; }
        public string Estado { get; set; }

        
        public DateTime FechaProximaChapia => CalcularProximaChapia(Preferencia);
        public int DiasSinChapia { get; private set; }
        public DateTime ProximaChapia { get; private set; }
        public double CostoTotal { get; private set; }
        public double CostoSinIVA => CostoTotal / 1.13;
        public double IVA => CostoTotal - CostoSinIVA;

        public void ActualizarPropiedades(Mantenimiento mantenimientoActualizado)
        {
            this.FechaEjecutado = mantenimientoActualizado.FechaEjecutado;
            this.FechaAgendado = mantenimientoActualizado.FechaAgendado;
            this.AreaPropiedadM2 = mantenimientoActualizado.AreaPropiedadM2;
            this.AreaCercaVivaM2 = mantenimientoActualizado.AreaCercaVivaM2;
            this.Preferencia = mantenimientoActualizado.Preferencia;
            this.TipoZacate = mantenimientoActualizado.TipoZacate;
            this.ProductoAplicado = mantenimientoActualizado.ProductoAplicado;
            this.ProductoAplicadoNombre = mantenimientoActualizado.ProductoAplicadoNombre;
            this.CostoChapiaPorM2 = mantenimientoActualizado.CostoChapiaPorM2;
            this.CostoAplicacionPorM2 = mantenimientoActualizado.CostoAplicacionPorM2;
            this.Estado = mantenimientoActualizado.Estado;

            
            this.ActualizarDatosMantenimiento(new List<Clientes>()); 
        }

        public void ActualizarDatosMantenimiento(List<Clientes> clientes)
        {
            
            DiasSinChapia = (DateTime.Now - FechaEjecutado).Days;

            
            var cliente = clientes.FirstOrDefault(c => c.Identificacion == ClienteId.ToString());
            if (cliente != null)
            {
                Preferencia = (DateTime.Now.Month >= 5 && DateTime.Now.Month <= 10)
                    ? cliente.PreferenciaVerano
                    : cliente.PreferenciaInvierno;

                ProximaChapia = CalcularProximaChapia(Preferencia);
            }

            
            CostoTotal = CalcularCostoTotal();
        }


        
        public int CalcularDiasSinChapia()
        {
            var diasDesdeChapia = (DateTime.Now - FechaEjecutado).Days;
            return diasDesdeChapia;
        }

        
        public DateTime CalcularProximaChapia(string preferencia)
        {
            DateTime proximaChapia;

            if (preferencia.Equals("Quincenal", StringComparison.OrdinalIgnoreCase))
            {
                proximaChapia = FechaEjecutado.AddDays(14); 
            }
            else if (preferencia.Equals("Mensual", StringComparison.OrdinalIgnoreCase))
            {
                proximaChapia = FechaEjecutado.AddMonths(1); 
            }
            else
            {
                throw new ArgumentException("Preferencia no válida. Debe ser 'Quincenal' o 'Mensual'.");
            }

            FechaAgendado = proximaChapia; 
            return proximaChapia;
        }


        public double CalcularCostoTotal()
        {
            
            double totalM2 = AreaPropiedadM2 + AreaCercaVivaM2;

            
            double costoSinIVA = (totalM2 * CostoChapiaPorM2) + (totalM2 * CostoAplicacionPorM2);

            
            double iva = costoSinIVA * 0.13;

            
            double costoTotalConIVA = costoSinIVA + iva;

            return costoTotalConIVA;
        }



    }
}
