using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDESUR___PROYECTO.Data
{
    public class PagoRepository
    {
        private readonly string _cs;
        public PagoRepository(string connectionString) => _cs = connectionString;

        public long Registrar(long facturaId, decimal monto, string medio,
                              string referencia, string observacion)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("dbo.sp_Pagos_Registrar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@factura_id", facturaId);
                cmd.Parameters.AddWithValue("@monto", monto);
                cmd.Parameters.AddWithValue("@medio_pago", medio);
                cmd.Parameters.AddWithValue("@referencia", (object)referencia ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@observacion", (object)observacion ?? DBNull.Value);

                var outParam = new SqlParameter("@pago_id", SqlDbType.BigInt)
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