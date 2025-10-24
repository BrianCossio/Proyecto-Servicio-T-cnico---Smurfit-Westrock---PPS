using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories
{
    public class AsociarClienteVM
    {
        public int id_maquina { get; set; }
        public string serie { get; set; }
        public string cuit { get; set; } // Cliente seleccionado
        public int? cliente_asociado { get; set; }
        public List<ClienteVM> clientes { get; set; }
        public List<SucursalClienteVM> sucursales { get; set; }
    }
}
