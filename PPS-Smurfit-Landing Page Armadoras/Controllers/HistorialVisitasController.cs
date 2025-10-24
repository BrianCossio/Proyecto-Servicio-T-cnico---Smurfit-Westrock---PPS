using System.Security.Claims;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Repos;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Services;

namespace PPS_Smurfit_Landing_Page_Armadoras.Controllers
{
    public class HistorialVisitasController : Controller
    {
        private readonly IHistorialVisitasRepository _historialVisitasRepo;

        public HistorialVisitasController(IHistorialVisitasRepository historialVisitasRepo)
        {
            _historialVisitasRepo = historialVisitasRepo;
        }

        [Authorize]
        public async Task<IActionResult> IndexHistorialVisitas()
        {
            var historialVisitas = await _historialVisitasRepo.ObtenerHistorialVisitas();
            return View(historialVisitas);
        }

        [Authorize]
        public async Task<IActionResult> CrearHistorialVisita()
        {
            var empaques = await _historialVisitasRepo.ObtenerEmpaques();
            var tecnicos = await _historialVisitasRepo.ObtenerTecnicos();

            var model = new CrearHistorialVisitasVM
            {
                HistorialVisita = new HistorialVisitasVM(),
                Empaques = empaques,
                //Series = series,
                Tecnicos = tecnicos
            };

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("CrearHistorialVisita", model);

            }

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearHistorialVisita(CrearHistorialVisitasVM model)
        {
            // Limpia errores del ModelState para las propiedades que no se envían en el formulario, esto es por las listas creadas en la VM para los desplegables
            ModelState.Remove("Empaques");
            ModelState.Remove("Tecnicos");
            ModelState.Remove("Asistencias");

            // Valida que marca y modelo (readonly) coincidan con la serie por seguridad
            var datos = await _historialVisitasRepo.ObtenerDatosPorSerie(model.HistorialVisita.serie);
            if (datos == null || model.HistorialVisita.marca != (datos as dynamic).marca || model.HistorialVisita.modelo != (datos as dynamic).modelo)
            {
                ModelState.AddModelError("", "La marca y el modelo deben coincidir con la serie seleccionada.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Calcula la próxima visita automáticamente TAMBIEN en el backend por seguridad, para evitar que se modifique desde consola en el explorador
                    if (model.HistorialVisita.finalizacion.HasValue)
                    {
                        model.HistorialVisita.prox_pm = model.HistorialVisita.finalizacion.Value.AddMonths(6);
                    }

                    await _historialVisitasRepo.CrearHistorialVisita(model.HistorialVisita);
                    TempData["Success"] = "Historial de visita creado correctamente.";

                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    {
                        return Json(new { success = true });
                    }

                    
                    return RedirectToAction(nameof(IndexHistorialVisitas));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error al crear el historial de visita: {ex.Message}");
                }
            }
            // Recargar listas en caso de error
            model.Empaques = await _historialVisitasRepo.ObtenerEmpaques();
            model.Tecnicos = await _historialVisitasRepo.ObtenerTecnicos();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_CrearHistorialVisita", model);
            }

            return View(model);
        }

        //***********PARA EDITAR*********************

        [Authorize(Roles = "administrador")]
        public async Task<IActionResult> EditarHistorialVisita(int id)
        {
            var historialVisita = await _historialVisitasRepo.ObtenerHistorialVisitaPorId(id);
            if (historialVisita == null)
            {
                return NotFound();
            }

            var empaques = await _historialVisitasRepo.ObtenerEmpaques();
            //var series = await _historialVisitasRepo.ObtenerSeries();
            var series = await _historialVisitasRepo.ObtenerSeriesPorEmpaque(historialVisita.empaque ?? string.Empty);
            var tecnicos = await _historialVisitasRepo.ObtenerTecnicos();
            //var marcas = await _historialVisitasRepo.ObtenerMarcas(); 
            //var modelos = await _historialVisitasRepo.ObtenerModelos();

            var model = new CrearHistorialVisitasVM
            {
                HistorialVisita = historialVisita,
                Empaques = empaques,
                //Series = series,
                Tecnicos = tecnicos
            };
            //para formulario ventana
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("EditarHistorialVisita", model);
            }

            return View(model);
        }

        [Authorize(Roles = "administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarHistorialVisita(CrearHistorialVisitasVM model)
        {
            // Limpia errores del ModelState para las propiedades que no se envían en el formulario, esto es por las listas creadas en la VM para los desplegables
            ModelState.Remove("Empaques");
            //ModelState.Remove("Series");
            //ModelState.Remove("Marcas");
            //ModelState.Remove("Modelos");
            ModelState.Remove("Tecnicos");
            ModelState.Remove("Asistencias");

            // Valida que marca y modelo (readonly) coincidan con la serie por seguridad
            var datos = await _historialVisitasRepo.ObtenerDatosPorSerie(model.HistorialVisita.serie);
            if (datos == null || model.HistorialVisita.marca != (datos as dynamic).marca || model.HistorialVisita.modelo != (datos as dynamic).modelo)
            {
                ModelState.AddModelError("", "La marca y el modelo deben coincidir con la serie seleccionada.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Calcula la próxima visita automáticamente TAMBIEN en el backend por seguridad, para evitar que se modifique desde consola en el explorador
                    if (model.HistorialVisita.finalizacion.HasValue)
                    {
                        model.HistorialVisita.prox_pm = model.HistorialVisita.finalizacion.Value.AddMonths(6);
                    }

                    await _historialVisitasRepo.ActualizarHistorialVisita(model.HistorialVisita);
                    TempData["Success"] = "Historial de visita actualizado correctamente.";
                    return RedirectToAction(nameof(IndexHistorialVisitas));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error al actualizar el historial de visita: {ex.Message}");
                }
            }
            // Recargar listas en caso de error
            model.Empaques = await _historialVisitasRepo.ObtenerEmpaques();
            model.Tecnicos = await _historialVisitasRepo.ObtenerTecnicos();
            

            //para formulario ventana
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_EditarHistorialVisita", model);
            }

            return View(model);
        }

        //****para los scripts del formulario****
       
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ObtenerSeriesPorEmpaque(string empaque)
        {
            var series = await _historialVisitasRepo.ObtenerSeriesPorEmpaque(empaque);
            return Json(series);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ObtenerDatosPorSerie(string serie)
        {
            var datos = await _historialVisitasRepo.ObtenerDatosPorSerie(serie);
            return Json(datos);
        }

        //*******TEST de EMAIL SOLO PARA PROBAR
        //[Authorize]
        //[HttpGet]
        //public async Task<IActionResult> TestEmail()
        //{
        //    var emailService = HttpContext.RequestServices.GetRequiredService<IEmailService>();
        //    try
        //    {
        //        await emailService.SendEmailAsync(
        //            new List<string> { "briancossio96@gmail.com" },
        //            "Prueba de correo",
        //            "<p>Este es un correo de prueba desde la aplicación.</p>"
        //        );
        //        return Ok("Correo enviado");
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Error al enviar el correo: {ex.Message}");
        //    }
        //}

        //**********Para exportar EXCEL*********************
        [Authorize]
        public async Task<IActionResult> ExportToExcel()
        {
            var visitas = await _historialVisitasRepo.ObtenerHistorialVisitas();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("HistorialVisitas");

            worksheet.Cell(1, 1).Value = "ID";
            worksheet.Cell(1, 2).Value = "Empaque";
            worksheet.Cell(1, 3).Value = "Serie";
            worksheet.Cell(1, 4).Value = "Asistencia";
            worksheet.Cell(1, 5).Value = "Técnico";
            worksheet.Cell(1, 6).Value = "Técnico 1";
            worksheet.Cell(1, 7).Value = "Técnico 2";
            worksheet.Cell(1, 8).Value = "Técnico 3";
            worksheet.Cell(1, 9).Value = "Finalización";
            worksheet.Cell(1, 10).Value = "Próximo PM";
            worksheet.Cell(1, 11).Value = "Estado Mecánico";
            worksheet.Cell(1, 12).Value = "Estado Neumático";
            worksheet.Cell(1, 13).Value = "Estado Electrónico";
            worksheet.Cell(1, 14).Value = "Descripción";
            worksheet.Cell(1, 15).Value = "Marca";
            worksheet.Cell(1, 16).Value = "Modelo";
            worksheet.Cell(1, 17).Value = "Estado";

            int row = 2;
            foreach (var visita in visitas)
            {
                worksheet.Cell(row, 1).Value = visita.id;
                worksheet.Cell(row, 2).Value = visita.empaque;
                worksheet.Cell(row, 3).Value = visita.serie;
                worksheet.Cell(row, 4).Value = visita.asistencia;
                worksheet.Cell(row, 5).Value = visita.tecnico;
                worksheet.Cell(row, 6).Value = visita.tecnico1;
                worksheet.Cell(row, 7).Value = visita.tecnico2;
                worksheet.Cell(row, 8).Value = visita.tecnico3;
                worksheet.Cell(row, 9).Value = visita.finalizacion?.ToString("yyyy-MM-dd HH:mm:ss");
                worksheet.Cell(row, 10).Value = visita.prox_pm.ToString("yyyy-MM-dd HH:mm:ss");
                worksheet.Cell(row, 11).Value = visita.estado_mecanico;
                worksheet.Cell(row, 12).Value = visita.estado_neumatico;
                worksheet.Cell(row, 13).Value = visita.estado_electronico;
                worksheet.Cell(row, 14).Value = visita.descripcion;
                worksheet.Cell(row, 15).Value = visita.marca;
                worksheet.Cell(row, 16).Value = visita.modelo;
                worksheet.Cell(row, 17).Value = visita.estado;
                row++;
            }

            worksheet.Row(1).Style.Font.Bold = true;
            worksheet.Columns().AdjustToContents();

            //using var stream = new MemoryStream();
            var stream = new MemoryStream();// Sin 'using' para evitar cerrar el stream
            workbook.SaveAs(stream);
            stream.Position = 0;

            var fileName = $"HistorialVisitas_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}
