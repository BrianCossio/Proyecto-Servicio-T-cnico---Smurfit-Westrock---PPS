using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories
{
    public class ClienteVM
    {
        [Required(ErrorMessage = "El CUIT es obligatorio")]
        [RegularExpression(@"^[0-9]{10,11}$", ErrorMessage = "El CUIT debe tener entre 10 y 11 dígitos numéricos")]
        public string? cuit { get; set; }

        [Required(ErrorMessage = "La razón social es obligatoria")]
        public string? razon_social { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string? nombre { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio")]
        public string? estado_cliente { get; set; }
    }
}
