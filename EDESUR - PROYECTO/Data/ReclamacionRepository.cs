using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDESUR___PROYECTO.Data
{
    public class ReclamacionRepository
    {
        private readonly string _cs;
        public ReclamacionRepository(string connectionString) => _cs = connectionString;

        public long Abrir(int usuarioId, string tipo, string canal, string descripcion, long? facturaId)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("dbo.sp_Reclamaciones_Abrir", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@usuario_id", usuarioId);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@canal", canal);
                cmd.Parameters.AddWithValue("@descripcion", descripcion);
                cmd.Parameters.AddWithValue("@factura_id", (object)facturaId ?? DBNull.Value);

                var outParam = new SqlParameter("@reclamacion_id", SqlDbType.BigInt)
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