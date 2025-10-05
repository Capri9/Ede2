using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDESUR___PROYECTO.Data
{
    public sealed class UsuarioRow
    {
        public int UsuarioId { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string TipoDocumento { get; set; }
        public string Documento { get; set; }
        public string Sexo { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string Estado { get; set; }
    }

    public class UsuarioRepository
    {
        private readonly string _cs;
        public UsuarioRepository(string connectionString) => _cs = connectionString;

        public int Crear(UsuarioRow u)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("dbo.sp_Usuarios_Create", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nombres", u.Nombres);
                cmd.Parameters.AddWithValue("@apellidos", u.Apellidos);
                cmd.Parameters.AddWithValue("@tipo_documento", u.TipoDocumento);
                cmd.Parameters.AddWithValue("@documento", u.Documento);
                cmd.Parameters.AddWithValue("@sexo", (object)u.Sexo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@fecha_nac", (object)u.FechaNacimiento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@email", (object)u.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@telefono", (object)u.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@direccion", (object)u.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@estado", u.Estado ?? "ACTIVO");

                var pOut = new SqlParameter("@usuario_id", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(pOut);

                cn.Open();
                cmd.ExecuteNonQuery();

                return (int)pOut.Value;
            }
        }

        public List<UsuarioRow> Listar(string estado = null)
        {
            var lista = new List<UsuarioRow>();
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("dbo.sp_Usuarios_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@estado", (object)estado ?? DBNull.Value);

                cn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        lista.Add(new UsuarioRow
                        {
                            UsuarioId = rd.GetInt32(rd.GetOrdinal("usuario_id")),
                            Nombres = rd["nombres"].ToString(),
                            Apellidos = rd["apellidos"].ToString(),
                            TipoDocumento = rd["tipo_documento"].ToString(),
                            Documento = rd["documento"].ToString(),
                            Sexo = rd["sexo"].ToString(),
                            FechaNacimiento = rd["fecha_nac"] == DBNull.Value ? null : (DateTime?)rd["fecha_nac"],
                            Email = rd["email"].ToString(),
                            Telefono = rd["telefono"].ToString(),
                            Direccion = rd["direccion"].ToString(),
                            Estado = rd["estado"].ToString()
                        });
                    }
                }
            }
            return lista;
        }
    }
}