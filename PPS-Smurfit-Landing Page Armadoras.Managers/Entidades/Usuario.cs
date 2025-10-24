using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.Entidades
{
    public class Usuario
    {
        public int id_usuario { get; set; }
        [Required(ErrorMessage = "El legajo es obligatorio")]//Mensajes de error que se mostraran en la view con ModelState
        [Range(1, int.MaxValue, ErrorMessage = "El legajo debe ser un número positivo")]
        public int numero_legajo { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder los 50 caracteres")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "El nombre solo puede contener letras y espacios.")]
        public string nombre_usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(50, ErrorMessage = "El apellido no puede exceder los 50 caracteres")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "El apellido solo puede contener letras y espacios.")]
        public string apellido_usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "El email no tiene un formato válido")]
        [StringLength(255, ErrorMessage = "El email no puede exceder los 255 caracteres")]
        public string email { get; set; } = string.Empty;

        [Required(ErrorMessage = "El rol es obligatorio")]
        [RegularExpression("tecnico|administrador", ErrorMessage = "El rol debe ser 'tecnico' o 'administrador'")]
        public string rol { get; set; } = string.Empty;
        public DateTime fecha_alta { get; set; }

        //***para contraseña de login
        public string contrasena_hash { get; set; } = string.Empty;
        public bool debe_cambiar_contrasena { get; set; } = true;

    }
}
