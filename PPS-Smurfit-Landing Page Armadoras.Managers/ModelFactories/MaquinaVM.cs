using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories
{
    public class MaquinaVM
    {
        public int id_maquina { get; set; } 
        public string? serie { get; set; } 
        public string? nombre_cliente { get; set; }
        public string? localidad { get; set; }
        public string? provincia { get; set; }
        public string? industria { get; set; } 
        public string? equipo { get; set; } 
        public string? modelo { get; set; } 
        public string? marca { get; set; } 
        public string? estado { get; set; }
        //public int id_sucursal {  get; set; }
        //public string? planta { get; set; }
        public float produccion { get; set; }
       
    }

}
