using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories
{
    public class SucursalClienteVM
    {
        public int id_sucursal { get; set; }
        public string? cuit { get; set; }
        public string? ubicacion { get; set; }
        public string? provincia { get; set; }
        public string? planta { get; set; }
        public string? mercado { get; set; }
        public DateTime? fecha_alta { get; set; }
        public string? estado_sucursal { get; set; }
        
    }
}
