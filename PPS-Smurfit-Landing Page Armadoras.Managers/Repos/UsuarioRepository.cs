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
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObtenerUsuarioPorLegajo(int numeroLegajo);
        Task<List<Usuario>> ObtenerListaUsuarios();
        Task<int> CrearUsuario(Usuario usuario);
        Task<bool> ModificarUsuario(Usuario usuario);
        Task<bool> EliminarUsuario(int idUsuario);
        Task<bool> ExisteLegajoAsync(int numeroLegajo);
        Task<List<string>> ObtenerEmailsTecnicosAsync();
        Task<bool> ModificarSoloDatosUsuario(Usuario usuario);

    }
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly string _connectionString;

        public UsuarioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private IDbConnection Connection => new NpgsqlConnection(_connectionString);
        public async Task<Usuario?> ObtenerUsuarioPorLegajo(int legajo)//se usa para el login o para obtener un usuario
        {
            using var db = Connection;
            string sql = @"
        SELECT 
            id_usuario,
            numero_legajo,
            nombre_usuario,
            apellido_usuario,
            email,
            rol,
            fecha_alta,
            contrasena_hash,
            debe_cambiar_contrasena
        FROM public.usuario
        WHERE numero_legajo = @numero_legajo";
            return await db.QueryFirstOrDefaultAsync<Usuario>(sql, new { numero_legajo = legajo });
        }

        public async Task<List<Usuario>> ObtenerListaUsuarios()//obtiene la lista de usuarios 
        {
            using var db = Connection;
            string sql = @"
                    SELECT id_usuario, numero_legajo, nombre_usuario, apellido_usuario, email, rol, fecha_alta
                    FROM public.usuario
                    ORDER BY rol";
            return (await db.QueryAsync<Usuario>(sql)).ToList();
        }

        public async Task<int> CrearUsuario(Usuario usuario)//inserta el usuario nuevo y retorna su id *** agregado contraseña hash
        {
            using var db = Connection;
            var id = await db.ExecuteScalarAsync<int>(
                "INSERT INTO usuario (nombre_usuario, apellido_usuario, email, numero_legajo, rol, contrasena_hash) " +
                "VALUES (@nombre_usuario, @apellido_usuario, @email, @numero_legajo, @rol, @contrasena_hash) " +
                "RETURNING id_usuario",
                usuario
            );
            return id;
        }

        public async Task<bool> ModificarSoloDatosUsuario(Usuario usuario)//devuelve true si se modifico al menos 1 registro de los datos del usuario o falso si el usuario no existe.
        {
            using var db = Connection;
            var registrosMod = await db.ExecuteAsync(
                "UPDATE usuario SET nombre_usuario = @nombre_usuario, " +
                "apellido_usuario = @apellido_usuario, email = @email, rol = @rol " +
                "WHERE numero_legajo = @numero_legajo",
                usuario
            );
            return registrosMod > 0;
        }

        public async Task<bool> ModificarUsuario(Usuario usuario)//devuelve true si se modifico al menos 1 registro de los datos del usuario o falso si el usuario no existe.
        {
            using var db = Connection;
            var registrosMod = await db.ExecuteAsync(
                "UPDATE usuario SET nombre_usuario = @nombre_usuario, " +
                "apellido_usuario = @apellido_usuario, email = @email, rol = @rol, " +
                "contrasena_hash = @contrasena_hash, debe_cambiar_contrasena = @debe_cambiar_contrasena " +
                "WHERE numero_legajo = @numero_legajo",
                usuario
            );
            return registrosMod > 0;
        }

        public async Task<bool> EliminarUsuario(int legajo)//borra al usuario seleccionado por id, ***hay que ver como afecta esto a la tabla taller e historial
        {
            using var db = Connection;
            var registrosMod = await db.ExecuteAsync(
            "DELETE FROM usuario WHERE numero_legajo = @numero_legajo",
            new { numero_legajo = legajo }
        );
            return registrosMod > 0;
        }

        public async Task<bool> ExisteLegajoAsync(int numeroLegajo)
        {
            using var db = Connection;
            string sql = "SELECT EXISTS(SELECT 1 FROM usuario WHERE numero_legajo = @numeroLegajo)";
            return await db.ExecuteScalarAsync<bool>(sql, new { numeroLegajo });
        }


        //*****Para las notificaciones por mail por modificaciones del admin*********
        public async Task<List<string>> ObtenerEmailsTecnicosAsync()
        {
            using var db = Connection;
            var sql = "SELECT email FROM usuario WHERE rol = 'tecnico' AND email IS NOT NULL AND email <> ''";
            var emails = await db.QueryAsync<string>(sql);
            return emails.ToList();
        }

    }
}
