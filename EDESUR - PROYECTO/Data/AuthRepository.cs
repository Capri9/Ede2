using System;
using System.Data;
using System.Data.SqlClient;

namespace EDESUR___PROYECTO.Data
{
    /// <summary>
    /// Fila de autenticación obtenida desde sp_Auth_GetForLogin.
    /// </summary>
    public sealed class AuthLoginRow
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Rol { get; set; }
        public string PasswordPlain { get; set; }  
        public string Estado { get; set; }
    }

    public class AuthRepository
    {
        private readonly string _cs;
        public AuthRepository(string connectionString) => _cs = connectionString ?? throw new ArgumentNullException(nameof(connectionString));

        public AuthLoginRow GetForLogin(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return null;

            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("dbo.sp_Auth_GetForLogin", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@username", username);

                cn.Open();
                using (var rd = cmd.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!rd.Read()) return null;

                    return new AuthLoginRow
                    {
                        UserId = rd["usuario_id"] != DBNull.Value ? Convert.ToInt32(rd["usuario_id"]) : 0,
                        Username = rd["username"] as string,
                        Rol = rd["rol"] as string,
                        PasswordPlain = rd["password_plain"] as string,  
                        Estado = rd["estado"] as string
                    };
                }
            }
        }

        public void RegisterAttempt(string username, bool success)
        {
            if (string.IsNullOrWhiteSpace(username)) return;

            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("dbo.sp_Auth_RegisterAttempt", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@success", success);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
