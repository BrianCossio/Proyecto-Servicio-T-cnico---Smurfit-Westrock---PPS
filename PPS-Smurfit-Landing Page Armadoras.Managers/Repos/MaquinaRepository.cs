using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Npgsql;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Entidades;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.Repos
{
    public interface IMaquinaRepository
    {
        Task<Maquina> ObtenerMaquinaPorId(int idMaquina);
        Task ActualizarMaquina(Maquina maquina);
        Task CrearMaquina(Maquina maquina);
        Task<List<Maquina>> ObtenerMaquinasOnly();

        //Para asociar cliente a maquina
        Task AsociarCliente(int idMaquina, int clienteAsociado);
        Task DesasociarCliente(int idMaquina);

        //boton dar de baja
        Task DarBajaMaquina(int idMaquina);

        //boton enviar a taller
        Task EnviarMaquinaATaller(int idMaquina);

        //Para la vista Ubicacion actual de maquinas
        Task<IEnumerable<UbicacionActualMaquinasVM>> ObtenerUbicacionActualMaquinas();
    }
    public class MaquinaRepository : IMaquinaRepository
    {
        private readonly string _connectionString;

        public MaquinaRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection Connection => new NpgsqlConnection(_connectionString);

        public async Task<List<Maquina>> ObtenerMaquinasOnly()
        {
            using var db = Connection;
            string sql = @"
            SELECT 
                m.id_maquina, m.modelo, m.serie, m.marca, m.produccion, m.estado, 
                m.cliente_asociado, s.mercado, s.planta
            FROM maquinas m
            LEFT JOIN sucursales_clientes s ON m.cliente_asociado = s.id_sucursal
            ORDER BY 
                CASE m.estado
                    WHEN 'activo' THEN 1
                    WHEN 'taller' THEN 2
                    WHEN 'back-up' THEN 3
                    WHEN 'baja' THEN 4
                    ELSE 5
                END";

            return (await db.QueryAsync<Maquina>(sql)).ToList();
        }


        public async Task<Maquina> ObtenerMaquinaPorId(int idMaquina)
        {
            using var db = Connection;
            string sql = @"
            SELECT 
                m.id_maquina, m.modelo, m.serie, m.marca, m.produccion, m.estado, 
                m.cliente_asociado, s.mercado, s.planta
            FROM maquinas m
            LEFT JOIN sucursales_clientes s ON m.cliente_asociado = s.id_sucursal
            WHERE m.id_maquina = @idMaquina";
            return await db.QueryFirstOrDefaultAsync<Maquina>(sql, new { idMaquina });
        }

        // Actualizar una máquina, usado por el administrador
        public async Task ActualizarMaquina(Maquina maquina)
        {
            using var db = Connection;
            string sql = @"
            UPDATE maquinas 
            SET modelo = @modelo, serie = @serie, marca = @marca, produccion = @produccion
            WHERE id_maquina = @id_maquina";//se quitó estado del editar
            await db.ExecuteAsync(sql, maquina);
        }


        // Crear Maquina, solo admin
        public async Task CrearMaquina(Maquina maquina)
        {
            using var db = Connection;
            db.Open();
            using var transaction = db.BeginTransaction();

            try
            {
                // 1. Insertar en maquinas
                string insertMaquinaSql = @"
        INSERT INTO public.maquinas (
            modelo,
            serie,
            marca,
            produccion,
            estado
            
        )
        VALUES (
            @modelo,
            @serie,
            @marca,
            @produccion,
            'back-up'
            
        )";//estado "back-up" es el predeterminado al crear

                await db.ExecuteAsync(insertMaquinaSql, maquina, transaction);

                // 2. Insertar en estados_maquinas con valores NULL
                string insertEstadosSql = @"
        INSERT INTO public.estados_maquinas (
            serie,
            estado_mecanico,
            estado_electronico,
            estado_neumatico
        )
        VALUES (
            @serie,
            NULL, NULL, NULL
        )";

                await db.ExecuteAsync(insertEstadosSql, new { maquina.serie }, transaction);

                transaction.Commit();
            }
            catch (PostgresException ex)
            {
                transaction.Rollback();

                if (ex.SqlState == "23505")
                {
                    // Puede ser por clave duplicada en maquinas o estados_maquinas
                    throw new InvalidOperationException("Error: Ya existe una máquina con esta serie o ya tiene estados asignados.");
                }

                throw new InvalidOperationException($"Error en la base de datos al crear la máquina: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new InvalidOperationException("Error inesperado al crear la máquina.", ex);
            }
            finally
            {
                db.Close();
            }
        }

        public async Task AsociarCliente(int idMaquina, int clienteAsociado)
        {
            using var db = Connection;
            db.Open();
            using var transaction = db.BeginTransaction();
            try
            {
                // Verificar si la máquina está en estado "back-up"
                string sqlCheckEstado = "SELECT estado FROM maquinas WHERE id_maquina = @idMaquina";
                var estado = await db.QueryFirstOrDefaultAsync<string>(sqlCheckEstado, new { idMaquina }, transaction);

                if (estado != "back-up")
                {
                    throw new InvalidOperationException("Solo se pueden asociar máquinas en estado 'back-up'.");
                }

                // Actualizar la máquina para asociarla al cliente y cambiar su estado a "activo"
                string sql = "UPDATE maquinas SET cliente_asociado = @clienteAsociado, estado = 'activo' WHERE id_maquina = @idMaquina";
                await db.ExecuteAsync(sql, new { idMaquina, clienteAsociado }, transaction);

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new InvalidOperationException($"Error al asociar la máquina: {ex.Message}", ex);
            }
        }

        public async Task DesasociarCliente(int idMaquina)
        {
            using var db = Connection;
            db.Open();
            using var transaction = db.BeginTransaction();
            try
            {
                // Verificar si la máquina está en estado "activo"
                string sqlCheckEstado = "SELECT estado FROM maquinas WHERE id_maquina = @idMaquina";
                var estado = await db.QueryFirstOrDefaultAsync<string>(sqlCheckEstado, new { idMaquina }, transaction);

                if (estado != "activo" && estado != "taller")
                {
                    throw new InvalidOperationException("Solo se pueden desasociar máquinas en estado 'activo' o 'taller'.");
                }

                // Desasociar la máquina y cambiar su estado a "back-up"
                string sql = "UPDATE maquinas SET cliente_asociado = NULL, estado = 'back-up' WHERE id_maquina = @idMaquina";
                await db.ExecuteAsync(sql, new { idMaquina }, transaction);

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new InvalidOperationException($"Error al desasociar la máquina: {ex.Message}", ex);
            }
        }

        public async Task DarBajaMaquina(int idMaquina)
        {
            using var db = Connection;
            db.Open();
            using var transaction = db.BeginTransaction();
            try
            {
                string sqlCheckEstado = "SELECT estado FROM maquinas WHERE id_maquina = @idMaquina";
                var estado = await db.QueryFirstOrDefaultAsync<string>(sqlCheckEstado, new { idMaquina }, transaction);
                if (estado == "baja")
                {
                    throw new InvalidOperationException("La máquina ya está en estado 'baja'.");
                }

                string sql = "UPDATE maquinas SET cliente_asociado = NULL, estado = 'baja' WHERE id_maquina = @idMaquina";
                await db.ExecuteAsync(sql, new { idMaquina }, transaction);
                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new InvalidOperationException($"Error al dar de baja la máquina: {ex.Message}", ex);
            }
            finally
            {
                db.Close();
            }
        }

        public async Task EnviarMaquinaATaller(int idMaquina)
        {
            using var db = Connection;
            db.Open();
            using var transaction = db.BeginTransaction();
            try
            {
                string sqlCheckEstado = "SELECT estado FROM maquinas WHERE id_maquina = @idMaquina";
                var estado = await db.QueryFirstOrDefaultAsync<string>(sqlCheckEstado, new { idMaquina }, transaction);
                if (estado == "baja")
                {
                    throw new InvalidOperationException("No se puede enviar a taller una máquina en estado 'baja'.");
                }

                // Verifica si la sucursal con id_sucursal = 67 existe
                string sqlCheckSucursal = "SELECT COUNT(*) FROM sucursales_clientes WHERE id_sucursal = 67";
                var sucursalExists = await db.QueryFirstOrDefaultAsync<int>(sqlCheckSucursal, null, transaction);
                if (sucursalExists == 0)
                {
                    throw new InvalidOperationException("La sucursal con id_sucursal = 67 no existe.");
                }

                string sql = "UPDATE maquinas SET cliente_asociado = 67, estado = 'taller' WHERE id_maquina = @idMaquina";
                await db.ExecuteAsync(sql, new { idMaquina }, transaction);
                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new InvalidOperationException($"Error al enviar la máquina a taller: {ex.Message}", ex);
            }
            finally
            {
                db.Close();
            }
        }


        //Para la vista de Ubicacion actual de maquinas******Tal vez haya que agregar que muestre estado Taller si se aplica luego***
        public async Task<IEnumerable<UbicacionActualMaquinasVM>> ObtenerUbicacionActualMaquinas()
        {
            using var db = Connection;
            string sql = @"
                SELECT 
                    c.cuit,
                    c.razon_social,
                    sc.mercado,
                    c.nombre AS nombre,
                    sc.planta,
                    sc.ubicacion,
                    sc.provincia,
                    m.marca,
                    m.modelo,
                    m.serie,
                    sc.id_sucursal
                FROM maquinas m
                INNER JOIN sucursales_clientes sc ON m.cliente_asociado = sc.id_sucursal
                INNER JOIN clientes c ON sc.cuit = c.cuit
                WHERE m.estado IN ('activo', 'taller')
                  AND sc.estado_sucursal = 'activo'
                  AND c.estado_cliente = 'activo'
                ORDER BY c.cuit;
            ";

            return (await db.QueryAsync<UbicacionActualMaquinasVM>(sql)).ToList();
        }



    }
}