using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.Entidades
{
    public class Maquina
    {
        public int id_maquina { get; set; }
        //required public string equipo { get; set; }
        required public string modelo { get; set; }
        required public string serie { get; set; }
        required public string marca { get; set; }
        //required public string planta { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "La producción debe ser un número positivo.")]
        required public int produccion { get; set; }

        public string? estado { get; set; }
        //required public int? id_sucursal { get; set; }
        public int? cliente_asociado { get; set; } // FK a id_sucursal
        public string? mercado { get; set; } // De sucursales_clientes
        public string? planta { get; set; } // De sucursales_clientes

    }
}
