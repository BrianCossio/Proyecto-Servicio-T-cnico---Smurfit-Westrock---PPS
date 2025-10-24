using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories
{
    public class HistorialVisitasVM
    {
        public int id {  get; set; }
        [Required(ErrorMessage = "El empaque es obligatorio")]
        public string? empaque { get; set; }
        //[Required(ErrorMessage = "La máquina es obligatoria")]
        //public string? maquina { get; set; }
        [Required(ErrorMessage = "La marca es obligatoria")]
        public string? marca { get; set; }
        [Required(ErrorMessage = "El modelo es obligatoria")]
        public string? modelo { get; set; }

        [Required(ErrorMessage = "La serie es obligatoria")]
        public string? serie { get; set; }
        [Required(ErrorMessage = "El estado es obligatoria")]
        public int estado { get; set; }
        public string? planta { get; set; }
        public string? asistencia { get; set; }
        [Required(ErrorMessage = "El técnico es obligatorio")]
        public string? tecnico { get; set; }
        public string? tecnico1 { get; set; }
        public string? tecnico2 { get; set; }
        public string? tecnico3 { get; set; }
        [Required(ErrorMessage = "La fecha y hora de finalización es obligatoria")]
        public DateTime? finalizacion { get; set; }
        public DateTime prox_pm { get; set; }
        [Required(ErrorMessage = "El estado mecánico es obligatorio")]
        [Range(0, 100, ErrorMessage = "El estado mecánico debe estar entre 0 y 100")]
        public int estado_mecanico { get; set; }
        [Required(ErrorMessage = "El estado neumático es obligatorio")]
        [Range(0, 100, ErrorMessage = "El estado neumático debe estar entre 0 y 100")]
        public int estado_neumatico { get; set; }
        [Required(ErrorMessage = "El estado electrónico es obligatorio")]
        [Range(0, 100, ErrorMessage = "El estado electrónico debe estar entre 0 y 100")]
        public int estado_electronico { get; set; }
        public string? descripcion { get; set; }

    }
    
}
