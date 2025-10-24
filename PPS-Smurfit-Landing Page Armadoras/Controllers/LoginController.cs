using System.Security.Claims;
using DocumentFormat.OpenXml.Math;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Repos;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Services;

namespace PPS_Smurfit_Landing_Page_Armadoras.Controllers
{
    public class LoginController : Controller
    {
        private readonly IUsuarioRepository _usuarioRepo;
        private readonly IEmailService _emailService;

        public LoginController(IUsuarioRepository usuarioRepo, IEmailService emailService)
        {
            _usuarioRepo = usuarioRepo;
            _emailService = emailService;
        }

        // Muestra el formulario
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // Procesa el login
        [HttpPost]
        public async Task<IActionResult> Index(int numeroLegajo, string contrasena)
        {
            var usuario = await _usuarioRepo.ObtenerUsuarioPorLegajo(numeroLegajo);
            
            if (usuario == null)
            {
                ViewBag.Mensaje = "Legajo no encontrado";
                return View();
            }

            if (string.IsNullOrEmpty(usuario.contrasena_hash))
            {
                ViewBag.Mensaje = "La contraseña no está configurada para este usuario";
                return View();
            }

            try
            {
                if (!BCrypt.Net.BCrypt.Verify(contrasena, usuario.contrasena_hash))
                {
                    ViewBag.Mensaje = "Legajo o contraseña incorrectos";
                    return View();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al verificar contraseña para legajo {numeroLegajo}: {ex.Message}");
                ViewBag.Mensaje = "Error al verificar la contraseña. Contacta al administrador.";
                return View();
            }

            // Login exitoso, se crean los claims:
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.id_usuario.ToString()),
                new Claim(ClaimTypes.Name, usuario.nombre_usuario),
                new Claim(ClaimTypes.Surname, usuario.apellido_usuario),
                new Claim(ClaimTypes.Role, usuario.rol), 
                new Claim(ClaimTypes.SerialNumber, usuario.numero_legajo.ToString())//se guarda el claim de legajo para usarlo en vistas
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));
            if (usuario.debe_cambiar_contrasena)//si en la bd la columna debeCambiarCOntraseña sigue como TRUE, redirige a cambiarContraseña
            {
                return RedirectToAction("CambiarContrasena", "Usuarios");
            }

            // Redirige al HistorialVisitas, si ya no es la primera vez que entra y ya cambio la contraseña
            return RedirectToAction("IndexHistorialVisitas", "HistorialVisitas");
        }

        // Muestra el formulario de recuperación de contraseña
        [HttpGet]
        public IActionResult OlvideMiContrasena()
        {
            return View();
        }

        // Procesa la solicitud de recuperación de contraseña
        [HttpPost]
        public async Task<IActionResult> OlvideMiContrasena(int numeroLegajo)
        {
            var usuario = await _usuarioRepo.ObtenerUsuarioPorLegajo(numeroLegajo);
            if (usuario == null)
            {
                ViewBag.Mensaje = "Legajo no encontrado.";
                return View();
            }

            if (string.IsNullOrEmpty(usuario.email))
            {
                ViewBag.Mensaje = "El usuario no tiene un correo electrónico registrado.";
                return View();
            }

            try
            {
                // Generar contraseña temporal
                string contrasenaTemporal = GenerarContrasenaAleatoria();
                usuario.contrasena_hash = BCrypt.Net.BCrypt.HashPassword(contrasenaTemporal);
                usuario.debe_cambiar_contrasena = true;

                // Actualizar usuario en la base de datos
                await _usuarioRepo.ModificarUsuario(usuario);

                // Enviar correo con la contraseña temporal
                await _emailService.SendEmailAsync(
                    usuario.email,
                    "Recuperación de Contraseña",
                    $"<p>Hola {usuario.nombre_usuario},</p>" +
                    $"<p>Hemos recibido una solicitud para restablecer tu contraseña. Usa la siguiente contraseña temporal para iniciar sesión:</p>" +
                    $"<p><strong>Contraseña temporal:</strong> {contrasenaTemporal}</p>" +
                    $"<p>Por seguridad, te pediremos que cambies tu contraseña al iniciar sesión.</p>" +
                    $"<p>Si no solicitaste este cambio, contacta al administrador.</p>" +
                    $"<p>Saludos,<br>Equipo Smurfit</p>"
                );

                ViewBag.Mensaje = "Se ha enviado una contraseña temporal a tu correo electrónico.";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al procesar recuperación de contraseña para legajo {numeroLegajo}: {ex.Message}");
                ViewBag.Mensaje = "Error al procesar la solicitud. Contacta al administrador.";
            }

            return View();
        }

        // Generar contraseña aleatoria (reutilizando la lógica de UsuariosController)
        private string GenerarContrasenaAleatoria()
        {
            const string caracteres = "abcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(caracteres, 8)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }



        public async Task<IActionResult> Logout() {
            //Cerramos sesión correctamente usando cookies:
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Login");// Redirige a la view login
        }

        // Acción para política de privacidad
        public IActionResult Privacidad()
        {
            return View();
        }

        // Acción para condiciones de servicio
        public IActionResult Condiciones()
        {
            return View();

        }
    }
}
