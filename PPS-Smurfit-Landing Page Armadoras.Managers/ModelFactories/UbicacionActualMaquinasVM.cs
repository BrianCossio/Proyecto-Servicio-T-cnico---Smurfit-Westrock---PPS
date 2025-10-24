using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories
{
    public class UbicacionActualMaquinasVM
    {
        public string? cuit {  get; set; }
        public string? razon_social { get; set; }
        public string? mercado { get; set; }
        public string? nombre { get; set; } //empaque, nombre cliente
        public string? planta {  get; set; }
        public string? id_sucursal { get; set; }
        public string? ubicacion { get; set; }//ciudad
        public string? provincia { get; set; }
        public string? marca { get; set; }
        public string? modelo { get; set; }
        public string? serie { get; set; }

    }
}
