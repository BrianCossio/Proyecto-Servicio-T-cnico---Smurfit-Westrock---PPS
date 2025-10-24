using System.Data;
using Dapper;
using Npgsql;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.Repos
{
    public interface IHistorialVisitasRepository
    {
        Task<List<string>> ObtenerEmpaques();
        Task<List<string>> ObtenerTecnicos();
        Task CrearHistorialVisita(HistorialVisitasVM historialVisita);
        Task<List<HistorialVisitasVM>> ObtenerHistorialVisitas();
        Task<object> ObtenerDatosPorSerie(string serie);
        Task<HistorialVisitasVM> ObtenerHistorialVisitaPorId(int id);
        Task ActualizarHistorialVisita(HistorialVisitasVM historialVisita);
        Task<List<string>> ObtenerSeriesPorEmpaque(string empaque);
        //para Email****
        Task<List<(HistorialVisitasVM Visita, List<string> Emails)>> ObtenerProximasVisitas(int dias);
    }

    public class HistorialVisitasRepository : IHistorialVisitasRepository
    {
        private readonly string _connectionString;

        public HistorialVisitasRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection Connection => new NpgsqlConnection(_connectionString);

        public async Task<List<string>> ObtenerEmpaques()
        {
            using var db = Connection;
            string sql = "SELECT nombre FROM clientes WHERE estado_cliente = 'activo' ORDER BY nombre";
            return (await db.QueryAsync<string>(sql)).ToList();
        }

        public async Task<List<string>> ObtenerTecnicos()
        {
            using var db = Connection;
            string sql = "SELECT nombre_usuario || ', ' || apellido_usuario FROM usuario WHERE rol = 'tecnico' ORDER BY nombre_usuario";
            return (await db.QueryAsync<string>(sql)).ToList();
        }

        public async Task CrearHistorialVisita(HistorialVisitasVM historialVisita)
        {
            using var db = Connection;
            db.Open();
            using var transaction = db.BeginTransaction();
            try
            {
                // Insertar en historial_visitas
                string sqlHistorial = @"
                    INSERT INTO historial_visitas (
                        empaque, marca, modelo, serie, estado, asistencia, tecnico, tecnico1, tecnico2, tecnico3,
                        finalizacion, prox_pm, estado_mecanico, estado_neumatico, estado_electronico, descripcion
                    )
                    VALUES (
                        @empaque, @marca, @modelo, @serie, @estado, @asistencia, @tecnico, @tecnico1, @tecnico2, @tecnico3,
                        @finalizacion, @prox_pm, @estado_mecanico, @estado_neumatico, @estado_electronico, @descripcion
                    )";
                await db.ExecuteAsync(sqlHistorial, historialVisita, transaction);

                // Actualizar estados_maquinas
                string sqlEstados = @"
                    UPDATE estados_maquinas
                    SET estado_mecanico = @estado_mecanico, 
                        estado_neumatico = @estado_neumatico, 
                        estado_electronico = @estado_electronico
                    WHERE serie = @serie";
                await db.ExecuteAsync(sqlEstados, historialVisita, transaction);

                // Actualizar produccion en maquinas
                string sqlMaquinas = @"
                    UPDATE maquinas
                    SET produccion = @estado
                    WHERE serie = @serie";
                await db.ExecuteAsync(sqlMaquinas, historialVisita, transaction);

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new InvalidOperationException($"Error al crear el historial de visita: {ex.Message}", ex);
            }
        }
        public async Task<List<HistorialVisitasVM>> ObtenerHistorialVisitas()
        {
            using var db = Connection;
            string sql = @"
                SELECT id, empaque, marca, modelo, serie, estado, asistencia, tecnico, tecnico1, tecnico2, tecnico3,
                       finalizacion, prox_pm, estado_mecanico, estado_neumatico, estado_electronico, descripcion
                FROM historial_visitas
                ORDER BY id DESC";
            return (await db.QueryAsync<HistorialVisitasVM>(sql)).ToList();
        }

        //******Para EDITAR******************
        public async Task<HistorialVisitasVM> ObtenerHistorialVisitaPorId(int id)
        {
            using var db = Connection;
            string sql = @"
        SELECT id, empaque, serie, asistencia, tecnico, tecnico1, tecnico2, tecnico3, finalizacion, 
               estado_mecanico, estado_neumatico, estado_electronico, descripcion, prox_pm, marca, modelo, estado
        FROM historial_visitas
        WHERE id = @id";
            return await db.QueryFirstOrDefaultAsync<HistorialVisitasVM>(sql, new { id });
        }

        public async Task ActualizarHistorialVisita(HistorialVisitasVM historialVisita)
        {
            using var db = Connection;
            db.Open();
            using var transaction = db.BeginTransaction();
            try
            {
                // Actualizar historial_visitas
                string sqlHistorial = @"
            UPDATE historial_visitas
            SET empaque = @empaque, serie = @serie, asistencia = @asistencia, tecnico = @tecnico, 
                tecnico1 = @tecnico1, tecnico2 = @tecnico2, tecnico3 = @tecnico3, 
                finalizacion = @finalizacion, estado_mecanico = @estado_mecanico, 
                estado_neumatico = @estado_neumatico, estado_electronico = @estado_electronico, 
                descripcion = @descripcion, prox_pm = @prox_pm, marca = @marca, modelo = @modelo, estado = @estado
            WHERE id = @id";
                await db.ExecuteAsync(sqlHistorial, historialVisita, transaction);

                // Actualizar estados_maquinas
                string sqlEstados = @"
            UPDATE estados_maquinas
            SET estado_mecanico = @estado_mecanico, 
                estado_neumatico = @estado_neumatico, 
                estado_electronico = @estado_electronico
            WHERE serie = @serie";
                await db.ExecuteAsync(sqlEstados, historialVisita, transaction);

                // Actualizar produccion en maquinas
                string sqlMaquinas = @"
            UPDATE maquinas
            SET produccion = @estado
            WHERE serie = @serie";
                await db.ExecuteAsync(sqlMaquinas, historialVisita, transaction);

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new InvalidOperationException($"Error al actualizar el historial de visita: {ex.Message}", ex);
            }
        }

        //***para los scripts del formulario***
        public async Task<object> ObtenerDatosPorSerie(string serie)
        {
            using var db = Connection;
            string sql = "SELECT marca, modelo, produccion FROM maquinas WHERE serie = @serie";
            var datos = await db.QueryFirstOrDefaultAsync(sql, new { serie });
            return datos;
        }
        public async Task<List<string>> ObtenerModelosPorMarca(string marca)
        {
            using var db = Connection;
            string sql = "SELECT DISTINCT modelo FROM maquinas WHERE marca = @marca ORDER BY modelo";//SELECT DISTINCT selecciona y ordena pero sin repetidos
            return (await db.QueryAsync<string>(sql, new { marca })).ToList();
        }

        public async Task<List<string>> ObtenerSeriesPorEmpaque(string empaque)
        {
            using var db = Connection;
            string sql = @"
                SELECT m.serie
                FROM maquinas m
                INNER JOIN sucursales_clientes sc ON m.cliente_asociado = sc.id_sucursal
                INNER JOIN clientes c ON sc.cuit = c.cuit
                WHERE c.nombre = @empaque
                AND c.estado_cliente = 'activo'
                AND m.estado IN ('activo', 'taller')
                AND sc.estado_sucursal = 'activo'
                ORDER BY m.serie"; // se agregó taller al estado de máquina y condición de cliente activo

            return (await db.QueryAsync<string>(sql, new { empaque })).ToList();
        }


        //********Para las notificaciones por Email********************
        public async Task<List<(HistorialVisitasVM Visita, List<string> Emails)>> ObtenerProximasVisitas(int dias)
        {
            using var db = Connection;
            try
            {
                string sql = @"
                    SELECT hv.id, hv.empaque, hv.serie, hv.asistencia, hv.tecnico, hv.tecnico1, hv.tecnico2, hv.tecnico3,
                           hv.finalizacion, hv.prox_pm, hv.estado_mecanico, hv.estado_neumatico, hv.estado_electronico,
                           hv.descripcion, hv.marca, hv.modelo, hv.estado
                    FROM historial_visitas hv
                    WHERE hv.prox_pm IS NOT NULL
                    AND DATE(hv.prox_pm AT TIME ZONE 'America/Argentina/Buenos_Aires')
                        = DATE(@fechaActual + INTERVAL '" + dias + @" days')";

                var fechaActual = DateTime.Today;
                var visitas = await db.QueryAsync<HistorialVisitasVM>(sql, new { fechaActual });
                Console.WriteLine($"Visitas encontradas para {dias} días: {visitas.Count()}");

                var result = new List<(HistorialVisitasVM Visita, List<string> Emails)>();
                foreach (var visita in visitas)
                {
                    var tecnicos = new List<string> { visita.tecnico, visita.tecnico1, visita.tecnico2, visita.tecnico3 }
                        .Where(t => !string.IsNullOrWhiteSpace(t))
                        .Distinct()
                        .ToList();

                    if (tecnicos.Any())
                    {
                        string sqlEmails = @"
                            SELECT email
                            FROM usuario
                            WHERE (nombre_usuario || ', ' || apellido_usuario) = ANY(@tecnicos)";
                        var emails = (await db.QueryAsync<string>(sqlEmails, new { tecnicos })).ToList();
                        Console.WriteLine($"Correos para visita ID {visita.id} (prox_pm: {visita.prox_pm}): {string.Join(", ", emails)}");
                        result.Add((visita, emails));
                    }
                    else
                    {
                        Console.WriteLine($"No se encontraron técnicos para visita ID {visita.id} (prox_pm: {visita.prox_pm})");
                        result.Add((visita, new List<string>()));
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ObtenerProximasVisitas (dias: {dias}): {ex.Message}\nStackTrace: {ex.StackTrace}");
                throw;
            }
        }

    }
}