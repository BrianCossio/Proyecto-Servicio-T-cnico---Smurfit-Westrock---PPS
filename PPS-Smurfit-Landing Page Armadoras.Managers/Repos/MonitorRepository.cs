using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Dapper;
using Npgsql;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.Repos
{

    public interface IMonitorRepository
    {
        Task<Dictionary<string, int>> GetEstadosMaquinas();
        Task<List<dynamic>> GetUltimasVisitas();
        Task<List<dynamic>> GetProximasVisitas();
        Task<List<DatosMapaVM>> GetProvinciasConMaquinas();
        Task<int> GuardarCoordenadas(int id_sucursal, decimal lat, decimal lon);
        Task<List<HistorialVisitasVM>> ObtenerUltimasDiezVisitas();


    }
    public class MonitorRepository: IMonitorRepository
    {
        private readonly string _connectionString;

        public MonitorRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection Connection => new NpgsqlConnection(_connectionString);

        //Grafico de torta de los estados del total de maquinas
        public async Task<Dictionary<string, int>> GetEstadosMaquinas()
        {
            using var db = Connection;
            string sql = @"
            SELECT estado, COUNT(*) as total 
            FROM maquinas 
            GROUP BY estado";
            var result = await db.QueryAsync(sql);
            var estados = new Dictionary<string, int>
        {
            { "activo", 0 },
            { "baja", 0 },
            { "back-up", 0 },
            { "taller", 0 }
        };
            foreach (var row in result)
            {
                estados[row.estado] = (int)row.total;
            }
            return estados;
        }
        //**********************************************************

        // Tablita de ultimas visitas finalizadas
        public async Task<List<dynamic>> GetUltimasVisitas()
        {
            using var db = Connection;
            string sql = @"
        SELECT empaque, serie, asistencia, finalizacion, estado_mecanico, estado_neumatico, estado_electronico
        FROM historial_visitas
        ORDER BY finalizacion DESC
        LIMIT 5";
            return (await db.QueryAsync(sql)).ToList();
        }

        //tablita de proximas visitas programadas
        public async Task<List<dynamic>> GetProximasVisitas()
        {
            using var db = Connection;
            string sql = @"
        SELECT empaque, serie, prox_pm
        FROM historial_visitas
        WHERE prox_pm IS NOT NULL AND prox_pm >= CURRENT_DATE
        ORDER BY prox_pm ASC
        LIMIT 5";
            return (await db.QueryAsync(sql)).ToList();
        }

        //***PARA EL MAPA***********
        public async Task<List<DatosMapaVM>> GetProvinciasConMaquinas()
        {
            try
            {
                using var db = Connection;
                string sql = @"
                SELECT 
                    sc.id_sucursal,
                    sc.cuit,
                    sc.ubicacion,
                    sc.provincia,
                    sc.lat,
                    sc.lon,
                    COUNT(m.id_maquina) as cantidad_maquinas,
                    STRING_AGG(m.serie, ', ') as series,
                    c.nombre
                FROM sucursales_clientes sc
                INNER JOIN maquinas m ON sc.id_sucursal = m.cliente_asociado
                INNER JOIN clientes c ON sc.cuit = c.cuit
                WHERE 
                    m.estado IN ('activo', 'taller')
                    AND c.estado_cliente = 'activo'
                    AND sc.estado_sucursal = 'activo'
                GROUP BY 
                    sc.id_sucursal,
                    sc.cuit,
                    sc.ubicacion,
                    sc.provincia,
                    sc.lat,
                    sc.lon,
                    c.nombre";

                var results = (await db.QueryAsync<DatosMapaVM>(sql)).ToList();
                Console.WriteLine($"Datos iniciales desde DB: {string.Join(", ", results.Select(r => $"ID={r.id_sucursal}, lat={r.lat}, lon={r.lon}, cantidad_maquinas={r.cantidad_maquinas}, series={r.series}, nombre={r.nombre}, cuit={r.cuit}"))}");
                return results;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error general en GetProvinciasConMaquinas: {ex.Message} - {ex.StackTrace}");
                throw;
            }
        }


        // Nuevo método para guardar coordenadas
        public async Task<int> GuardarCoordenadas(int id_sucursal, decimal lat, decimal lon)
        {
            try
            {
                using var db = Connection;
                string sql = "UPDATE sucursales_clientes SET lat = @lat, lon = @lon WHERE id_sucursal = @id_sucursal";
                int rowsAffected = await db.ExecuteAsync(sql, new { lat, lon, id_sucursal });
                Console.WriteLine($"Filas afectadas por UPDATE para ID {id_sucursal}: {rowsAffected}");
                return rowsAffected;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error guardando coordenadas para ID {id_sucursal}: {ex.Message} - {ex.StackTrace}");
                throw;
            }
        }

        //Para la tabla con semaforo***
        public async Task<List<HistorialVisitasVM>> ObtenerUltimasDiezVisitas()
        {
            using var db = Connection;
            string sql = @"
        SELECT id, empaque, marca, modelo, serie, finalizacion, prox_pm, estado_mecanico, estado_neumatico, estado_electronico
        FROM historial_visitas
        ORDER BY id DESC
        LIMIT 10";
            return (await db.QueryAsync<HistorialVisitasVM>(sql)).ToList();
        }
    }
}
