using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories
{
    public class CrearHistorialVisitasVM
    {   // Modelo de vista para el formulario
        public HistorialVisitasVM? HistorialVisita { get; set; }
        public List<string>? Empaques { get; set; }
        //public List<string> Maquinas { get; set; }
        //public List<string>? Marcas { get; set; }
        //public List<string>? Modelos { get; set; }
        //public List<string>? Series { get; set; }
        public List<string>? Tecnicos { get; set; }
        public List<string> Asistencias { get; set; } = new List<string> { "tareas taller", "remoto", "visita" };
    }
}
