using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Npgsql;
using PPS_Smurfit_Landing_Page_Armadoras.Managers.Entidades;

namespace PPS_Smurfit_Landing_Page_Armadoras.Managers.Repos
{
    public interface IMarcaModeloRepository
    {
        Task<List<Marca>> ObtenerMarcas();
        Task<List<Modelo>> ObtenerModelosPorMarca(string nombreMarca);
    }

    public class MarcaModeloRepository : IMarcaModeloRepository
    {
        private readonly string _connectionString;

        public MarcaModeloRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection Connection => new NpgsqlConnection(_connectionString);

        public async Task<List<Marca>> ObtenerMarcas()
        {
            using var db = Connection;
            string sql = "SELECT id_marca, nombre_marca FROM marcas_maquinas";
            return (await db.QueryAsync<Marca>(sql)).ToList();
        }

        public async Task<List<Modelo>> ObtenerModelosPorMarca(string nombreMarca)
        {
            using var db = Connection;
            string sql = @"
                SELECT m.id_modelo, m.nombre_modelo 
                FROM modelos_maquinas m 
                INNER JOIN marcas_maquinas mm ON m.id_marca = mm.id_marca 
                WHERE mm.nombre_marca = @nombreMarca";
            return (await db.QueryAsync<Modelo>(sql, new { nombreMarca })).ToList();
        }

    }
}
