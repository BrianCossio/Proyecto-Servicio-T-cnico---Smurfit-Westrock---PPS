using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories
{
    public class DatosMapaVM
    {
        public int id_sucursal { get; set; }
        public string? cuit { get; set; }
        public string? ubicacion { get; set; }
        public string? provincia { get; set; }
        public decimal? lat { get; set; } // propiedad para latitud
        public decimal? lon { get; set; } // propiedad para longitud
        public int? cantidad_maquinas { get; set; } // propiedad para contar máquinas
        public string? series { get; set; } // propiedad para series de máquinas
        public string? nombre { get; set; } // Nombre del cliente desde la tabla clientes
    }
}
