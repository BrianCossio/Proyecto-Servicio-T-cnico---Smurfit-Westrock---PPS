using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.Entidades
{
    public class Cliente
    {
        //public int id {  get; set; }
        public string? cuit { get; set; }
        public string? razon_social { get; set; }
        public string? nombre { get; set; }
        public string? estado_cliente { get; set; }

        public int id_sucursal { get; set; }
        public string? ubicacion { get; set; }
        public string? provincia { get; set; }
        public string? planta { get; set; }
        public string? mercado { get; set; }
        public DateTime? fecha_alta { get; set; }
        public string? estado_sucursal { get; set; }
    }
}
