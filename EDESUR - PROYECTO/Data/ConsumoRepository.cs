using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDESUR___PROYECTO.Data
{
    public class ConsumoRepository
    {
        private readonly string _cs;
        public ConsumoRepository(string connectionString) => _cs = connectionString;

        public long RegistrarLectura(int usuarioId, string periodo, string medidor,
                                     int lecturaAnterior, int lecturaActual,
                                     DateTime fechaLectura, string observacion)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("dbo.sp_Consumo_RegistrarLectura", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@usuario_id", usuarioId);
                cmd.Parameters.AddWithValue("@periodo", periodo);
                cmd.Parameters.AddWithValue("@medidor_numero", (object)medidor ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@lectura_anterior", lecturaAnterior);
                cmd.Parameters.AddWithValue("@lectura_actual", lecturaActual);
                cmd.Parameters.AddWithValue("@fecha_lectura", fechaLectura);
                cmd.Parameters.AddWithValue("@observacion", (object)observacion ?? DBNull.Value);

                var outParam = new SqlParameter("@consumo_id", SqlDbType.BigInt)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outParam);

                cn.Open();
                cmd.ExecuteNonQuery();
                return (long)outParam.Value;
            }
        }
    }
}
