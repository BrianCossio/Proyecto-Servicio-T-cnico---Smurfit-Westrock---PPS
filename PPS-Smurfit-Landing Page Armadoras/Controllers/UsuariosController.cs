using System.Security.Claims;
using DocumentFormat.OpenXml.Math;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Entidades;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Repos;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Services;

namespace PPS_Smurfit_Landing_Page_Armadoras.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly IUsuarioRepository _usuarioRepo;
        private readonly IEmailService _emailService;

        public UsuariosController(IUsuarioRepository usuarioRepo, IEmailService emailService)
        {
            _usuarioRepo = usuarioRepo;
            _emailService = emailService;
        }

        [Authorize(Roles = "administrador")]
        // GET
        public async Task<IActionResult> Index()
        {
            var usuarios = await _usuarioRepo.ObtenerListaUsuarios();
            return View(usuarios);
        }

        [Authorize(Roles = "administrador")]
        public IActionResult Crear()
        {
            try
            {
                return PartialView("_CrearUsuario", new Usuario());
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error en el servidor: " + ex.Message);
            }
        }


        [Authorize(Roles = "administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                if (await _usuarioRepo.ExisteLegajoAsync(usuario.numero_legajo))
                {
                    ModelState.AddModelError("", "El legajo ya existe. Por favor, ingrese otro.");
                    return PartialView("_CrearUsuario", usuario);
                }
                //**agregado para contraseña
                string contrasenaInicial = GenerarContrasenaAleatoria();
                usuario.contrasena_hash = BCrypt.Net.BCrypt.HashPassword(contrasenaInicial);
                //***********************
                var id = await _usuarioRepo.CrearUsuario(usuario);

                if (id > 0)
                {
                    // Enviar email con la contraseña inicial
                    try
                    {
                        await _emailService.SendEmailAsync(
                            usuario.email,
                            "Bienvenido - Nueva cuenta creada",
                            $"<p>Hola {usuario.nombre_usuario},</p>" +
                            $"<p>Se ha creado una cuenta para ti en el sistema. Usa la siguiente contraseña para iniciar sesión:</p>" +
                            $"<p><strong>Contraseña inicial:</strong> {contrasenaInicial}</p>" +
                            $"<p>Por seguridad, te pediremos que cambies tu contraseña al iniciar sesión por primera vez.</p>" +
                            $"<p>Si tienes alguna duda, contacta al administrador.</p>" +
                            $"<p>Saludos,<br>Equipo Smurfit</p>"
                        );
                    }
                    catch (Exception ex)
                    {
                        // Registrar el error
                        ModelState.AddModelError("", $"Usuario creado, pero hubo un error al enviar el email: {ex.Message}");
                    }

                    TempData["Success"] = "Usuario creado exitosamente.";
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Json(new { success = true, message = "Usuario creado exitosamente." });
                    }
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", "Error al crear el usuario.");
            }

            return PartialView("_CrearUsuario", usuario);
        }


        //****Para generar contraseña al crear usuario********
        private string GenerarContrasenaAleatoria()
        {
            const string caracteres = "abcdefghijklmnopqrstuvwxyz0123456789"; //ABCDEFGHIJKLMNOPQRSTUVWXYZ quité las mayusculas
            var random = new Random();
            return new string(Enumerable.Repeat(caracteres, 8)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        // GET: Usuarios/Modificar
        [Authorize(Roles = "administrador")]
        public async Task<IActionResult> Modificar(int legajo)
        {
            var usuario = await _usuarioRepo.ObtenerUsuarioPorLegajo(legajo);// Se identifica a los usuarios por legajo porque es UNICO y va ser no modificable
            if (usuario == null)
            {
                TempData["Error"] = "Usuario no encontrado.";
                return RedirectToAction("Index", "Usuarios");
            }
            return View(usuario);
        }

        // POST: Usuarios/Modificar
        [Authorize(Roles = "administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Modificar(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                var updated = await _usuarioRepo.ModificarSoloDatosUsuario(usuario);
                if (updated)
                {
                    TempData["Success"] = "Usuario actualizado exitosamente.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Error al actualizar el usuario.");
            }
            return View(usuario);
        }

        // GET: Usuarios/Eliminar
        [Authorize(Roles = "administrador")]
        public async Task<IActionResult> Eliminar(int legajo)
        {
            var legajoSesion = User.FindFirst(ClaimTypes.SerialNumber)?.Value;//Esto es para que no se pueda eliminar usando la URL, por seguridad
            int.TryParse(legajoSesion, out int legajoActual);
            
            var usuario = await _usuarioRepo.ObtenerUsuarioPorLegajo(legajo);
            if (legajoActual == legajo)
            {
                TempData["Error"] = "No puedes eliminar tu propio usuario.";
                return RedirectToAction("Index");
            }
            if (usuario == null)
            {
                TempData["Error"] = "Usuario no encontrado.";
                return RedirectToAction("Index", "Usuarios");
            }
            return View(usuario);
        }

        // POST: Usuarios/Eliminar
        [Authorize(Roles = "administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(int numero_legajo)
        {
            var legajoSesion = User.FindFirst(ClaimTypes.SerialNumber)?.Value;//Esto es para que no se pueda eliminar usando la URL, por seguridad
            int.TryParse(legajoSesion, out int legajoActual);
            
            try
            {
                var deleted = await _usuarioRepo.EliminarUsuario(numero_legajo);
                if (legajoActual == numero_legajo)
                {
                    TempData["Error"] = "No puedes eliminar tu propio usuario.";
                    return RedirectToAction("Index");
                }
                if (deleted)
                {
                    TempData["Success"] = "Usuario eliminado exitosamente.";
                }
                else
                {
                    TempData["Error"] = "Error al eliminar el usuario. Es posible que no exista.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al eliminar el usuario: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        //*********Para cambiar contraseña**********
        [Authorize]
        public IActionResult CambiarContrasena()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CambiarContrasena(string contrasenaActual, string nuevaContrasena, string repetirContrasena)
        {
            // Validar que los campos no estén vacíos o solo contengan espacios
            if (string.IsNullOrWhiteSpace(contrasenaActual))
            {
                ModelState.AddModelError("", "La contraseña actual es requerida.");
                return View();
            }

            if (string.IsNullOrWhiteSpace(nuevaContrasena))
            {
                ModelState.AddModelError("", "La nueva contraseña es requerida.");
                return View();
            }

            if (string.IsNullOrWhiteSpace(repetirContrasena))
            {
                ModelState.AddModelError("", "Debes repetir la nueva contraseña.");
                return View();
            }

            // Validar que las contraseñas nuevas coincidan
            if (nuevaContrasena != repetirContrasena)
            {
                ModelState.AddModelError("", "Las contraseñas nuevas no coinciden.");
                return View();
            }
            // Validar que la nueva contraseña contenga al menos una letra y un número **   APLICAR DESPUES ******
            //if (!System.Text.RegularExpressions.Regex.IsMatch(nuevaContrasena, @"^(?=.*[a-z])(?=.*[0-9]).{8,}$"))
            //{
            //    ModelState.AddModelError("", "La nueva contraseña debe contener al menos una letra y un número.");
            //    return View();
            //}

            // Validar longitud mínima de la nueva contraseña (opcional)
            //if (nuevaContrasena.Length < 8)
            //{
            //    ModelState.AddModelError("", "La nueva contraseña debe tener al menos 8 caracteres.");
            //    return View();
            //}

            var legajo = int.Parse(User.FindFirst(ClaimTypes.SerialNumber).Value);
            var usuario = await _usuarioRepo.ObtenerUsuarioPorLegajo(legajo);

            // Validar contraseña actual
            if (!BCrypt.Net.BCrypt.Verify(contrasenaActual, usuario.contrasena_hash))
            {
                ModelState.AddModelError("", "Contraseña actual incorrecta.");
                return View();
            }

            // Actualizar contraseña
            try
            {
                usuario.contrasena_hash = BCrypt.Net.BCrypt.HashPassword(nuevaContrasena);
                usuario.debe_cambiar_contrasena = false;
                await _usuarioRepo.ModificarUsuario(usuario);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al actualizar la contraseña: {ex.Message}");
                return View();
            }

            return RedirectToAction("IndexHistorialVisitas", "HistorialVisitas");
        }

        //[HttpPost]
        //[Authorize]
        //public async Task<IActionResult> CambiarContrasena(string contrasenaActual, string nuevaContrasena)
        //{
        //    var legajo = int.Parse(User.FindFirst(ClaimTypes.SerialNumber).Value);
        //    var usuario = await _usuarioRepo.ObtenerUsuarioPorLegajo(legajo);
        //    if (!BCrypt.Net.BCrypt.Verify(contrasenaActual, usuario.contrasena_hash))
        //    {
        //        ModelState.AddModelError("", "Contraseña actual incorrecta.");
        //        return View();
        //    }
        //    usuario.contrasena_hash = BCrypt.Net.BCrypt.HashPassword(nuevaContrasena);
        //    usuario.debe_cambiar_contrasena = false;
        //    await _usuarioRepo.ModificarUsuario(usuario);
        //    return RedirectToAction("IndexHistorialVisitas", "HistorialVisitas");
        //}

        //para generarme un hash para el admin
        //[Authorize(Roles = "administrador")]
        //[HttpGet]
        //public IActionResult GenerarHashPrueba()
        //{
        //    string contrasena = "123";
        //    string hash = BCrypt.Net.BCrypt.HashPassword(contrasena);
        //    return Content("Hash generado: " + hash);
        //}
    }
}
