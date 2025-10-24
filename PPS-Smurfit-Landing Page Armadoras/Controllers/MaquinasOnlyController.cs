using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Entidades;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Repos;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Services;

namespace PPS_Smurfit_Landing_Page_Armadoras.Controllers
{
    public class MaquinasOnlyController : Controller
    {
        private readonly IMaquinaRepository _maquinaRepo;
        private readonly IClienteRepository _clienteRepo;
        private readonly IEmailService _emailService;
        private readonly IUsuarioRepository _usuarioRepo;
        private readonly IMarcaModeloRepository _marcaModeloRepo;
        private readonly ILogger<MaquinasOnlyController> _logger;

        public MaquinasOnlyController(IMaquinaRepository maquinaRepo, IClienteRepository clienteRepo, IEmailService emailService, IUsuarioRepository usuarioRepository, IMarcaModeloRepository marcaModeloRepo, ILogger<MaquinasOnlyController> logger)
        {
            _maquinaRepo = maquinaRepo;
            _clienteRepo = clienteRepo;
            _emailService = emailService;
            _usuarioRepo = usuarioRepository;
            _marcaModeloRepo = marcaModeloRepo;
            _logger = logger;//para notificar error por consola
        }

        [Authorize(Roles = "administrador")]
        public async Task<IActionResult> IndexMaquinasOnly()
        {
            var maquinasOnly = await _maquinaRepo.ObtenerMaquinasOnly();
            return View(maquinasOnly); // Obtiene las maquinas de la Bd y las envia a la vista
        }

        [Authorize]
        public async Task<IActionResult> IndexMaquinasTecnicos()
        {
            var maquinasTecnicos = await _maquinaRepo.ObtenerMaquinasOnly();
            return View(maquinasTecnicos); // Obtiene las maquinas de la Bd y las envia a la vista
        }

        [Authorize]
        public async Task<IActionResult> IndexUbicacionActualMaquinas()//vista de ubicacion actual de maquinas
        {
            var ubicacionActualMaquinas = await _maquinaRepo.ObtenerUbicacionActualMaquinas();
            return View(ubicacionActualMaquinas);
        }

        [Authorize(Roles = "administrador")]
        public async Task<IActionResult> CrearMaquina()//paso a ser async Task
        {
            var marcas = await _marcaModeloRepo.ObtenerMarcas();
            ViewBag.Marcas = marcas;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("CrearMaquina");
            }
            return View();
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearMaquina(Maquina maquina)
        {
            if (!ModelState.IsValid)
            {
                var marcas = await _marcaModeloRepo.ObtenerMarcas();
                ViewBag.Marcas = marcas;

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return PartialView("CrearMaquina", maquina); // Devolver la vista completa como parcial
                }
                return View(maquina);
            }

            try
            {
                await _maquinaRepo.CrearMaquina(maquina);
                TempData["Success"] = "Máquina creada correctamente.";

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Máquina creada correctamente." });
                }
                
                return RedirectToAction("IndexMaquinasOnly");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Error inesperado al crear la máquina.");
            }

            var marcasError = await _marcaModeloRepo.ObtenerMarcas();
            ViewBag.Marcas = marcasError;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("CrearMaquina", maquina);
            }
            return View(maquina);
        }

        [Authorize(Roles = "administrador")]
        public async Task<IActionResult> EditarMaquina(int id)
        {
            var maquina = await _maquinaRepo.ObtenerMaquinaPorId(id);
            if (maquina == null) {

                return NotFound();

            }

            var marcas = await _marcaModeloRepo.ObtenerMarcas();
            var modelos = await _marcaModeloRepo.ObtenerModelosPorMarca(maquina.marca);
            ViewBag.Marcas = marcas;
            ViewBag.Modelos = modelos;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("EditarMaquina", maquina); // Devolver la vista completa como parcial
            }

            return View(maquina);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarMaquina(Maquina maquina)
        {
            if (!ModelState.IsValid)
            {
                var marcas = await _marcaModeloRepo.ObtenerMarcas();
                var modelos = await _marcaModeloRepo.ObtenerModelosPorMarca(maquina.marca);
                ViewBag.Marcas = marcas;
                ViewBag.Modelos = modelos;

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return PartialView("EditarMaquina", maquina);
                }
                return View(maquina);
            }

            try
            {
                var maquinaOriginal = await _maquinaRepo.ObtenerMaquinaPorId(maquina.id_maquina);
                await _maquinaRepo.ActualizarMaquina(maquina);
                await EnviarNotificacionTecnicosAsync("Modificación de Máquina", maquina, maquinaOriginal);
                TempData["Success"] = "Máquina actualizada correctamente.";

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Máquina actualizada correctamente." });
                }
                
                return RedirectToAction("IndexMaquinasOnly");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Error inesperado al actualizar la máquina.");

                var marcas = await _marcaModeloRepo.ObtenerMarcas();
                var modelos = await _marcaModeloRepo.ObtenerModelosPorMarca(maquina.marca);
                ViewBag.Marcas = marcas;
                ViewBag.Modelos = modelos;

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return PartialView("EditarMaquina", maquina);
                }
                return View(maquina);
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ObtenerModelosPorMarca(string nombreMarca)
        {
            var modelos = await _marcaModeloRepo.ObtenerModelosPorMarca(nombreMarca);
            return Json(modelos);
        }

        //ASOCIAR MAQUINA
        [Authorize(Roles = "administrador")]
        public async Task<IActionResult> AsociarCliente(int id)
        {
            var maquina = await _maquinaRepo.ObtenerMaquinaPorId(id);
            if (maquina == null)
            {
                return NotFound();
            }

            var clientes = await _clienteRepo.ObtenerClientesActivos();
            var model = new AsociarClienteVM
            {
                id_maquina = id,
                serie = maquina.serie,
                clientes = clientes,
                sucursales = new List<SucursalClienteVM>()
            };

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("AsociarCliente", model); // Devolver la vista completa como parcial
            }
            return View(model);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsociarCliente(AsociarClienteVM model)
        {
            // Eliminar las listas del ModelState para evitar validación
            ModelState.Remove("clientes");
            ModelState.Remove("sucursales");

            if (ModelState.IsValid && model.cliente_asociado.HasValue)
            {
                try
                {
                    await _maquinaRepo.AsociarCliente(model.id_maquina, model.cliente_asociado.Value);
                    var sucursal = await _clienteRepo.ObtenerSoloSucursalPorId(model.cliente_asociado.Value);
                    var cuit = sucursal?.cuit ?? "Desconocido";
                    await EnviarNotificacionTecnicosAsync("Asociación de Máquina a Sucursal", model, sucursal);
                    TempData["Success"] = "Cliente asociado correctamente.";

                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Json(new { success = true, message = "Cliente asociado correctamente." });
                    }
                    
                    return RedirectToAction(nameof(IndexMaquinasOnly));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message); // Agregar el mensaje de error al ModelState
                }
            }

            // Recargar datos en caso de error
            model.clientes = await _clienteRepo.ObtenerClientesActivos();
            model.sucursales = model.cuit != null
                ? await _clienteRepo.ObtenerSucursalesPorClienteActivo(model.cuit)
                : new List<SucursalClienteVM>();
            if (!model.cliente_asociado.HasValue)
            {
                ModelState.AddModelError("cliente_asociado", "Debe seleccionar una sucursal.");
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("AsociarCliente", model);
            }
            return View(model);
        }

        [Authorize(Roles = "administrador")]
        [HttpGet]
        public async Task<IActionResult> ObtenerSucursalesPorCliente(string cuit)
        {
            var sucursales = await _clienteRepo.ObtenerSucursalesPorClienteActivo(cuit);
            var result = sucursales.Select(s => new { s.id_sucursal, nombre = $"{s.mercado} - {s.planta} - {s.ubicacion}" }).ToList();
            return Json(result);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DesasociarCliente(int idMaquina)
        {
            try
            {
                await _maquinaRepo.DesasociarCliente(idMaquina);
                TempData["Success"] = "Cliente desasociado correctamente.";

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Cliente desasociado correctamente." });
                }
                
                return RedirectToAction(nameof(IndexMaquinasOnly));
            }
            catch (InvalidOperationException ex)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = false, message = ex.Message });
                }
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(IndexMaquinasOnly));
            }
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DarBajaMaquina(int idMaquina)
        {
            try
            {
                var maquina = await _maquinaRepo.ObtenerMaquinaPorId(idMaquina);
                if (maquina == null)
                {
                    return NotFound();
                }
                await _maquinaRepo.DarBajaMaquina(idMaquina);
                await EnviarNotificacionTecnicosAsync("Máquina dada de baja", maquina);
                TempData["Success"] = "Máquina dada de baja correctamente.";

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Máquina dada de baja correctamente." });
                }
                
                return RedirectToAction(nameof(IndexMaquinasOnly));
            }
            catch (InvalidOperationException ex)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = false, message = ex.Message });
                }
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(IndexMaquinasOnly));
            }
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnviarMaquinaATaller(int idMaquina)
        {
            try
            {
                var maquina = await _maquinaRepo.ObtenerMaquinaPorId(idMaquina);
                if (maquina == null)
                {
                    return NotFound();
                }
                await _maquinaRepo.EnviarMaquinaATaller(idMaquina);
                await EnviarNotificacionTecnicosAsync("Máquina enviada a taller", maquina);
                TempData["Success"] = "Máquina enviada a taller correctamente.";

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Máquina enviada a taller correctamente." });
                }
                
                return RedirectToAction(nameof(IndexMaquinasOnly));
            }
            catch (InvalidOperationException ex)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = false, message = ex.Message });
                }
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(IndexMaquinasOnly));
            }
        }


        // ******Para las notificaciones por mail de modificaciones del admin********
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
                _logger.LogError($"Error al enviar notificación a técnicos: {ex.Message}");
            }
        }

        private string ConstruirCuerpoCorreo(string subject, object elemento, object original)
        {
            string body = "<h3>Notificación de Modificación</h3>";
            if (elemento is Maquina maquina)
            {
                if (subject == "Máquina dada de baja")
                {
                    body += "<p>Se ha dado de baja la máquina con los siguientes detalles:</p>";
                }
                else if (subject == "Máquina enviada a taller")
                {
                    body += "<p>Se ha enviado a Taller la máquina con los siguientes detalles:</p>";
                }
                else
                {
                    body += "<p>Se ha modificado la máquina con los siguientes detalles:</p>";
                }
                body += $"<ul><li>Serie: {maquina.serie}</li><li>Marca: {maquina.marca}</li><li>Modelo: {maquina.modelo}</li><li>Producción: {maquina.produccion}</li><li>Estado: {maquina.estado}</li></ul>";
                if (original is Maquina maquinaOriginal)
                {
                    body += "<p>Detalles originales:</p>";
                    body += $"<ul><li>Serie: {maquinaOriginal.serie}</li><li>Marca: {maquinaOriginal.marca}</li><li>Modelo: {maquinaOriginal.modelo}</li><li>Producción: {maquinaOriginal.produccion}</li><li>Estado: {maquinaOriginal.estado}</li></ul>";
                }
            }
            else if (elemento is AsociarClienteVM asociacion && original is SucursalClienteVM sucursal)
            {
                body += $"<p>Se ha asociado la máquina con Serie: {asociacion.serie} a la sucursal con ID: {sucursal.id_sucursal} del cliente con CUIT: {sucursal.cuit}.</p>";
                body += $"<p>Detalles de la sucursal:</p><ul><li>Ubicación: {sucursal.ubicacion}</li><li>Provincia: {sucursal.provincia}</li><li>Planta: {sucursal.planta}</li><li>Mercado: {sucursal.mercado}</li></ul>";
            }
            return body;
        }
    }
}
