using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Repos;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Services;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.BackgroundServices
{
    public class ProxPmNotificationService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ProxPmNotificationService> _logger;

        public ProxPmNotificationService(IServiceProvider serviceProvider, ILogger<ProxPmNotificationService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var historialVisitasRepo = scope.ServiceProvider.GetRequiredService<IHistorialVisitasRepository>();
                    var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                    foreach (var dias in new[] { 7, 1 })
                    {
                        var proximasVisitas = await historialVisitasRepo.ObtenerProximasVisitas(dias);
                        foreach (var (visita, emails) in proximasVisitas)
                        {
                            if (emails.Any())
                            {
                                var subject = $"Recordatorio: Próxima visita de mantenimiento ({dias} día{(dias > 1 ? "s" : "")} restante{(dias > 1 ? "s" : "")})";
                                var body = $@"
                                    <h3>Recordatorio de Próxima Visita de Mantenimiento</h3>
                                    <p>Estimado/a Técnico/a,</p>
                                    <p>Se aproxima la fecha de la próxima visita de mantenimiento para la siguiente máquina:</p>
                                    <ul>
                                        <li><strong>Empaque</strong>: {visita.empaque}</li>
                                        <li><strong>Serie</strong>: {visita.serie}</li>
                                        <li><strong>Marca</strong>: {visita.marca}</li>
                                        <li><strong>Modelo</strong>: {visita.modelo}</li>
                                        <li><strong>Fecha de Próxima Visita</strong>: {visita.prox_pm:dd/MM/yyyy}</li>
                                    </ul>
                                    <p>Por favor, coordine las acciones necesarias.</p>
                                    <p>Saludos,<br>Sistema de Gestión de Visitas</p>";

                                await emailService.SendEmailAsync(emails, subject, body);
                                _logger.LogInformation($"Correo enviado para visita ID {visita.id} (prox_pm: {visita.prox_pm}, {dias} días)");
                            }
                            else
                            {
                                _logger.LogWarning($"No se encontraron correos para la visita ID {visita.id} (prox_pm: {visita.prox_pm})");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error en ProxPmNotificationService: {ex.Message}\nStackTrace: {ex.StackTrace}");
                }

                var now = DateTime.Now;
                var nextRun = now.Date.AddDays(1);
                var delay = nextRun - now;
                await Task.Delay(delay, stoppingToken);
                //await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}