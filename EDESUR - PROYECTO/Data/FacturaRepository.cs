using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDESUR___PROYECTO.Data
{
    public class FacturaRepository
    {
        private readonly string _cs;
        public FacturaRepository(string connectionString) => _cs = connectionString;

        public long GenerarDesdeConsumo(int usuarioId, string periodo, string numeroFactura,
                                        DateTime fechaEmision, int diasVencimiento,
                                        decimal cargoFijo, decimal precioKwh, decimal impuestoPct)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("dbo.sp_Facturas_GenerarDesdeConsumo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@usuario_id", usuarioId);
                cmd.Parameters.AddWithValue("@periodo", periodo);
                cmd.Parameters.AddWithValue("@numero_factura", numeroFactura);
                cmd.Parameters.AddWithValue("@fecha_emision", fechaEmision);
                cmd.Parameters.AddWithValue("@dias_vencimiento", diasVencimiento);
                cmd.Parameters.AddWithValue("@cargo_fijo", cargoFijo);
                cmd.Parameters.AddWithValue("@precio_kwh", precioKwh);
                cmd.Parameters.AddWithValue("@impuesto_pct", impuestoPct);

                var outParam = new SqlParameter("@factura_id", SqlDbType.BigInt)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outParam);

                cn.Open();
                cmd.ExecuteNonQuery();
                return (long)outParam.Value;
            }
        }

        public DataTable Listar(int usuarioId)
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("dbo.sp_Facturas_ListarPorUsuario", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@usuario_id", usuarioId);

                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}
