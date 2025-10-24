using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Npgsql;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Entidades;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.ModelFactories;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.Repos
{
    public interface IClienteRepository
    {
        Task<List<Cliente>> ObtenerClientes();
        //**********AMB ADMINS*********
        Task<List<ClienteVM>> ObtenerSoloClientes();
        Task<ClienteVM> ObtenerClientePorCuit(string cuit);
        Task CrearCliente(ClienteVM cliente);
        Task ActualizarCliente(ClienteVM cliente);
        Task CambiarEstadoCliente(string cuit, string nuevoEstado);
        Task<List<SucursalClienteVM>> ObtenerSucursalesPorCliente(string cuit);
        Task<SucursalClienteVM> ObtenerSoloSucursalPorId(int idSucursal);
        Task CrearSucursal(SucursalClienteVM sucursal);
        Task ActualizarSucursal(SucursalClienteVM sucursal);
        Task CambiarEstadoSucursal(int idSucursal, string nuevoEstado);

        //Para asociar cliente a maquina
        Task<List<ClienteVM>> ObtenerClientesActivos();
        Task<List<SucursalClienteVM>> ObtenerSucursalesPorClienteActivo(string cuit);
    }

    public class ClienteRepository : IClienteRepository
    {
        private readonly string _connectionString;

        public ClienteRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        private IDbConnection Connection => new NpgsqlConnection(_connectionString);

        public async Task<List<Cliente>> ObtenerClientes()
        {
            using var db = Connection;
            string sql = "SELECT * FROM vista_clientes_sucursales";
            return (await db.QueryAsync<Cliente>(sql)).ToList();
        }

        //*****************PARA ABM CLIENTES Y SUCURSALES solo para admins******************

        public async Task<List<ClienteVM>> ObtenerSoloClientes()
        {
            using var db = Connection;
            string sql = "SELECT cuit, razon_social, nombre, estado_cliente FROM clientes";
            return (await db.QueryAsync<ClienteVM>(sql)).ToList();
        }

        public async Task<ClienteVM> ObtenerClientePorCuit(string cuit)
        {
            using var db = Connection;
            string sql = "SELECT cuit, razon_social, nombre, estado_cliente quitado FROM clientes WHERE cuit = @cuit";
            return await db.QueryFirstOrDefaultAsync<ClienteVM>(sql, new { cuit });
        }

        public async Task CrearCliente(ClienteVM cliente)
        {
            using var db = Connection;
            string sql = "INSERT INTO clientes (cuit, razon_social, nombre, estado_cliente) VALUES (@cuit, @razon_social, @nombre, @estado_cliente)";
            await db.ExecuteAsync(sql, cliente);
        }

        public async Task ActualizarCliente(ClienteVM cliente)
        {
            using var db = Connection;
            string sql = "UPDATE clientes SET razon_social = @razon_social, nombre = @nombre WHERE cuit = @cuit"; //, estado_cliente = @estado_cliente quitado
            await db.ExecuteAsync(sql, cliente);
        }

        public async Task CambiarEstadoCliente(string cuit, string nuevoEstado)
        {
            using var db = Connection;
            db.Open();
            using var transaction = db.BeginTransaction();
            try
            {
                // Actualizar estado del cliente
                string sqlCliente = "UPDATE clientes SET estado_cliente = @nuevoEstado WHERE cuit = @cuit";
                await db.ExecuteAsync(sqlCliente, new { cuit, nuevoEstado }, transaction);

                // Si el cliente se desactiva, desactivar sus sucursales y manejar las máquinas
                if (nuevoEstado == "inactivo")
                {
                    // Obtener las sucursales del cliente
                    string sqlSucursales = "SELECT id_sucursal FROM sucursales_clientes WHERE cuit = @cuit";
                    var sucursales = await db.QueryAsync<int>(sqlSucursales, new { cuit }, transaction);

                    foreach (var idSucursal in sucursales)
                    {
                        // Desactivar la sucursal
                        string sqlDesactivarSucursal = "UPDATE sucursales_clientes SET estado_sucursal = 'baja' WHERE id_sucursal = @idSucursal";
                        await db.ExecuteAsync(sqlDesactivarSucursal, new { idSucursal }, transaction);

                        // Obtener y actualizar las máquinas asociadas a la sucursal
                        string sqlMaquinas = "SELECT serie FROM maquinas WHERE cliente_asociado = @idSucursal";
                        var series = await db.QueryAsync<string>(sqlMaquinas, new { idSucursal }, transaction);

                        foreach (var serie in series)
                        {
                            string sqlActualizarMaquina = @"
                        UPDATE maquinas 
                        SET cliente_asociado = NULL, 
                            estado = 'back-up' 
                        WHERE serie = @serie";
                            await db.ExecuteAsync(sqlActualizarMaquina, new { serie }, transaction);
                        }
                    }
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new InvalidOperationException($"Error al cambiar el estado del cliente, sus sucursales y las máquinas asociadas: {ex.Message}", ex);
            }
        }

        public async Task<List<SucursalClienteVM>> ObtenerSucursalesPorCliente(string cuit)
        {
            using var db = Connection;
            string sql = "SELECT id_sucursal, cuit, ubicacion, provincia, planta, mercado, fecha_alta, estado_sucursal FROM sucursales_clientes WHERE cuit = @cuit";
            return (await db.QueryAsync<SucursalClienteVM>(sql, new { cuit })).ToList();
        }

        public async Task<SucursalClienteVM> ObtenerSoloSucursalPorId(int idSucursal)
        {
            using var db = Connection;
            string sql = "SELECT id_sucursal, cuit, ubicacion, provincia, planta, mercado, fecha_alta, estado_sucursal FROM sucursales_clientes WHERE id_sucursal = @idSucursal";
            return await db.QueryFirstOrDefaultAsync<SucursalClienteVM>(sql, new { idSucursal });
        }

        public async Task CrearSucursal(SucursalClienteVM sucursal)
        {
            using var db = Connection;
            string sql = "INSERT INTO sucursales_clientes (cuit, ubicacion, provincia, planta, mercado, estado_sucursal) VALUES (@cuit, @ubicacion, @provincia, @planta, @mercado, @estado_sucursal)";
            await db.ExecuteAsync(sql, sucursal);
        }

        public async Task ActualizarSucursal(SucursalClienteVM sucursal)
        {
            using var db = Connection;
            string sql = "UPDATE sucursales_clientes SET ubicacion = @ubicacion, provincia = @provincia, planta = @planta, mercado = @mercado WHERE id_sucursal = @id_sucursal"; //, estado_sucursal = @estado_sucursal
            await db.ExecuteAsync(sql, sucursal);
        }

        public async Task CambiarEstadoSucursal(int idSucursal, string nuevoEstado)
        {
            using var db = Connection;
            db.Open();
            using var transaction = db.BeginTransaction();
            try
            {
                // Actualizar el estado de la sucursal
                string sqlSucursal = "UPDATE sucursales_clientes SET estado_sucursal = @nuevoEstado WHERE id_sucursal = @idSucursal";
                await db.ExecuteAsync(sqlSucursal, new { idSucursal, nuevoEstado }, transaction);

                // Si el nuevo estado es "baja", desasociar y actualizar las máquinas que estaban asociadas
                if (nuevoEstado == "baja")
                {
                    // Obtener las series de las máquinas asociadas a la sucursal
                    string sqlMaquinas = "SELECT serie FROM maquinas WHERE cliente_asociado = @idSucursal";
                    var series = await db.QueryAsync<string>(sqlMaquinas, new { idSucursal }, transaction);

                    // Actualizar cada máquina usando su serie
                    foreach (var serie in series)
                    {
                        string sqlActualizarMaquina = @"
                    UPDATE maquinas 
                    SET cliente_asociado = NULL, 
                        estado = 'back-up' 
                    WHERE serie = @serie";
                        await db.ExecuteAsync(sqlActualizarMaquina, new { serie }, transaction);
                    }
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new InvalidOperationException($"Error al cambiar el estado de la sucursal y actualizar las máquinas asociadas: {ex.Message}", ex);
            }
        }


        //PARA ASOCIAR CLIENTE A MAQUINA
        public async Task<List<ClienteVM>> ObtenerClientesActivos()
        {
            using var db = Connection;
            string sql = "SELECT cuit, razon_social, nombre, estado_cliente FROM clientes WHERE estado_cliente = 'activo'";
            return (await db.QueryAsync<ClienteVM>(sql)).ToList();
        }

        public async Task<List<SucursalClienteVM>> ObtenerSucursalesPorClienteActivo(string cuit)
        {
            using var db = Connection;
            string sql = @"
        SELECT id_sucursal, cuit, ubicacion, provincia, planta, mercado, fecha_alta, estado_sucursal
        FROM sucursales_clientes
        WHERE cuit = @cuit AND estado_sucursal = 'activo'";
            return (await db.QueryAsync<SucursalClienteVM>(sql, new { cuit })).ToList();
        }
    }
}
