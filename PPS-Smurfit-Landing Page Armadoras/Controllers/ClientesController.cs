using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Entidades;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Repos;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Services;

namespace PPS_Smurfit_Landing_Page_Armadoras.Controllers
{
    public class ClientesController : Controller
    {
        private readonly IClienteRepository _clienteRepo;
        private readonly IEmailService _emailService;
        private readonly IUsuarioRepository _usuarioRepo;
        private readonly ILogger<ClientesController> _logger;

        public ClientesController(IClienteRepository clienteRepo, IEmailService emailService, IUsuarioRepository usuarioRepo, ILogger<ClientesController> logger)
        {
            _clienteRepo = clienteRepo;
            _emailService = emailService;
            _usuarioRepo = usuarioRepo;
            _logger = logger;//para notificar error por consola
        }

        // Lista de provincias de Argentina
        private static readonly List<string> ProvinciasArgentina = new List<string>
        {
            "Buenos Aires", "Catamarca", "Chaco", "Chubut", "Córdoba", "Corrientes",
            "Entre Ríos", "Formosa", "Jujuy", "La Pampa", "La Rioja", "Mendoza",
            "Misiones", "Neuquén", "Río Negro", "Salta", "San Juan", "San Luis",
            "Santa Cruz", "Santa Fe", "Santiago del Estero", "Tierra del Fuego",
            "Tucumán"
        };

        [Authorize]
        public async Task<IActionResult> IndexClientes()
        {
            var clientes = await _clienteRepo.ObtenerClientes();
            return View(clientes);
        }

        //****************AMB CLIENTES SOLO ADMINS***********************
        [Authorize(Roles = "administrador")]
        public async Task<IActionResult> IndexSoloClientes()
        {
            var clientes = await _clienteRepo.ObtenerSoloClientes();
            return View(clientes);
        }

        [Authorize(Roles = "administrador")]
        public async Task<IActionResult> CrearSoloCliente()
        {
            return View();
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearCliente(ClienteVM model)
        {
            if (ModelState.IsValid)
            {
                await _clienteRepo.CrearCliente(model);
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true });
                }
                return RedirectToAction(nameof(IndexSoloClientes));
            }
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView(model);
            }
            return View(model);
        }

        [Authorize(Roles = "administrador")]
        public async Task<IActionResult> EditarSoloCliente(string cuit)
        {
            var cliente = await _clienteRepo.ObtenerClientePorCuit(cuit);
            if (cliente == null) return NotFound();
            return View(cliente);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarCliente(ClienteVM model)
        {
            ModelState.Remove("estado_cliente");
            if (ModelState.IsValid)
            {
                var clienteOriginal = await _clienteRepo.ObtenerClientePorCuit(model.cuit);
                await _clienteRepo.ActualizarCliente(model);
                await EnviarNotificacionTecnicosAsync("Modificación de Cliente", model, clienteOriginal);

                TempData["Success"] = "Cliente actualizado correctamente.";

                return RedirectToAction(nameof(IndexSoloClientes));
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView(model);
            }

            return View(model);
        }


        [Authorize(Roles = "administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstadoCliente(string cuit, string nuevoEstado)
        {
            await _clienteRepo.CambiarEstadoCliente(cuit, nuevoEstado);
            return RedirectToAction(nameof(IndexSoloClientes));

        }

        [Authorize(Roles = "administrador")]
        public async Task<IActionResult> IndexSoloSucursales(string cuit)
        {
            var sucursales = await _clienteRepo.ObtenerSucursalesPorCliente(cuit);
            ViewBag.cuit = cuit;
            return View(sucursales);
        }

        [Authorize(Roles = "administrador")]
        public async Task<IActionResult> CrearSoloSucursal(string cuit)
        {
            var model = new SucursalClienteVM { cuit = cuit };
            ViewBag.Provincias = ProvinciasArgentina; // Pasar la lista de provincias
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView(model);
            }
            return View(model);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearSucursal(SucursalClienteVM sucursal)
        {

            if (!ProvinciasArgentina.Contains(sucursal.provincia))
            {
                ModelState.AddModelError("provincia", "Seleccione una provincia válida.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Provincias = ProvinciasArgentina;
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return PartialView("CrearSoloSucursal", sucursal);
                }
                return View("CrearSoloSucursal", sucursal);
            }

            try
            {
                await _clienteRepo.CrearSucursal(sucursal);
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true });
                }
                TempData["Success"] = "Sucursal creada correctamente.";
                return RedirectToAction("IndexSoloSucursales", new { cuit = sucursal.cuit });
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Error al crear la sucursal.");
                ViewBag.Provincias = ProvinciasArgentina;
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return PartialView("CrearSoloSucursal", sucursal);
                }
                return View("CrearSoloSucursal", sucursal);
            }
        }

        [Authorize(Roles = "administrador")]
        public async Task<IActionResult> EditarSoloSucursal(int idSucursal)
        {

            var sucursal = await _clienteRepo.ObtenerSoloSucursalPorId(idSucursal);
            if (sucursal == null)
            {
                return NotFound();
            }
            ViewBag.Provincias = ProvinciasArgentina; // Pasar la lista de provincias
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView(sucursal);
            }
            return View(sucursal);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarSucursal(SucursalClienteVM sucursal)
        {
            if (!ProvinciasArgentina.Contains(sucursal.provincia))
            {
                ModelState.AddModelError("provincia", "Seleccione una provincia válida.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Provincias = ProvinciasArgentina;

                // Si la petición es AJAX, devolvemos solo el contenido del formulario con errores
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return PartialView("EditarSoloSucursal", sucursal);
                }

                // Si es navegación tradicional
                return View("EditarSoloSucursal", sucursal);
            }

            try
            {
                var sucursalOriginal = await _clienteRepo.ObtenerSoloSucursalPorId(sucursal.id_sucursal);
                await _clienteRepo.ActualizarSucursal(sucursal);
                await EnviarNotificacionTecnicosAsync("Modificación de Sucursal", sucursal, sucursalOriginal);

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Sucursal actualizada correctamente." });
                }


                TempData["Success"] = "Sucursal actualizada correctamente.";
                return RedirectToAction("IndexSoloSucursales", new { cuit = sucursal.cuit });
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Error al actualizar la sucursal.");
                ViewBag.Provincias = ProvinciasArgentina;

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return PartialView("EditarSoloSucursal", sucursal);
                }

                return View("EditarSoloSucursal", sucursal);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstadoSucursal(int idSucursal, string nuevoEstado, string cuit)
        {
            await _clienteRepo.CambiarEstadoSucursal(idSucursal, nuevoEstado);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true });
            }

            return RedirectToAction(nameof(IndexSoloSucursales), new { cuit });
        }

        //*******Notificacion por mail de modificaciones en cliente/sucursal*************
        private async Task EnviarNotificacionTecnicosAsync(string subject, object elemento, object original = null)
        {
            try
            {
                var tecnicosEmails = await _usuarioRepo.ObtenerEmailsTecnicosAsync();
                if (tecnicosEmails.Any())
                {
                    string body = ConstruirCuerpoCorreo(subject, elemento, original);
                    await _emailService.SendEmailAsync(tecnicosEmails, subject, body);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al enviar notificación a técnicos: {ex.Message}");//error por consola
            }
        }

        private string ConstruirCuerpoCorreo(string subject, object elemento, object original)
        {
            string body = "<h3>Notificación de Modificación</h3>";

            if (elemento is ClienteVM cliente)
            {
                body += "<p>Se ha modificado el cliente con los siguientes detalles:</p>";
                body += $"<ul><li>CUIT: {cliente.cuit}</li><li>Razón Social: {cliente.razon_social}</li><li>Nombre: {cliente.nombre}</li></ul>";
                if (original is ClienteVM clienteOriginal)
                {
                    body += "<p>Detalles originales:</p>";
                    body += $"<ul><li>CUIT: {clienteOriginal.cuit}</li><li>Razón Social: {clienteOriginal.razon_social}</li><li>Nombre: {clienteOriginal.nombre}</li></ul>";
                }
            }
            else if (elemento is SucursalClienteVM sucursal)
            {
                body += "<p>Se ha modificado la sucursal con los siguientes detalles:</p>";
                body += $"<ul><li>ID Sucursal: {sucursal.id_sucursal}</li><li>CUIT: {sucursal.cuit}</li><li>Ubicación: {sucursal.ubicacion}</li><li>Provincia: {sucursal.provincia}</li><li>Planta: {sucursal.planta}</li><li>Mercado: {sucursal.mercado}</li></ul>";
                if (original is SucursalClienteVM sucursalOriginal)
                {
                    body += "<p>Detalles originales:</p>";
                    body += $"<ul><li>ID Sucursal: {sucursalOriginal.id_sucursal}</li><li>CUIT: {sucursalOriginal.cuit}</li><li>Ubicación: {sucursalOriginal.ubicacion}</li><li>Provincia: {sucursalOriginal.provincia}</li><li>Planta: {sucursalOriginal.planta}</li><li>Mercado: {sucursalOriginal.mercado}</li></ul>";
                }
            }

            return body;
        }

    }

}