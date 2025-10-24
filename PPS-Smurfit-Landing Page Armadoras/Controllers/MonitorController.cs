using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Repos;

namespace PPS_Smurfit_Landing_Page_Armadoras.Controllers
{
    public class MonitorController : Controller
    {
        private readonly IMonitorRepository _monitorRepository;
        public MonitorController(IMonitorRepository monitorRepository)
        {
            _monitorRepository = monitorRepository;
        }
        [Authorize]
        public IActionResult IndexMonitor()
        {
            return View();
        }

        [Authorize]
        public IActionResult Mapa()
        {
            return View();
        }

        //grafico torta estados del total de maquinas
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetEstadosMaquinas()
        {
            var estados = await _monitorRepository.GetEstadosMaquinas();
            return Json(new
            {
                labels = new[] { "Activo", "Baja", "Back-up", "Taller" },
                data = new[] { estados["activo"], estados["baja"], estados["back-up"], estados["taller"] }
            });
        }

        //Tablita de ultimas visitas
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUltimasVisitas()
        {
            var visitas = await _monitorRepository.GetUltimasVisitas();
            return Json(visitas);
        }

        //tablita de proximas visitas programadas
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetProximasVisitas()
        {
            var visitas = await _monitorRepository.GetProximasVisitas();
            return Json(visitas);
        }

        //Mapa de argentina para mostrar maquinas en provincias
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetProvinciasConMaquinas()
        {
            try
            {
                var provincias = await _monitorRepository.GetProvinciasConMaquinas();
                return Json(provincias);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en controlador: {ex.Message} - {ex.StackTrace}");
                return StatusCode(500, "Error interno");
            }
        }
        
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> GuardarCoordenadas([FromBody] DatosMapaVM data)
        {
            try
            {
                if (data == null || data.id_sucursal == 0 || data.lat == null || data.lon == null)
                {
                    return BadRequest("Datos inválidos");
                }
                int rowsAffected = await _monitorRepository.GuardarCoordenadas(data.id_sucursal, (decimal)data.lat, (decimal)data.lon);
                return Ok($"Actualizadas {rowsAffected} filas");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en GuardarCoordenadas: {ex.Message} - {ex.StackTrace}");
                return StatusCode(500, "Error al guardar coordenadas");
            }
        }


        // Tabla de historial con semaforo
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUltimasDiezVisitas()
        {
            var visitas = await _monitorRepository.ObtenerUltimasDiezVisitas();
            return Json(visitas);
        }
    }
}
