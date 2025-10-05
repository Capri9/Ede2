using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDESUR___PROYECTO.Data
{
    public class TarifaRepository
    {
        private readonly string _cs;
        public TarifaRepository(string connectionString) => _cs = connectionString;

        public int CrearPeriodo(string codigo, string descripcion, DateTime fechaInicio, DateTime? fechaFin)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("dbo.sp_Tarifas_CrearPeriodo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@codigo", codigo);
                cmd.Parameters.AddWithValue("@descripcion", descripcion);
                cmd.Parameters.AddWithValue("@fecha_inicio", fechaInicio);
                cmd.Parameters.AddWithValue("@fecha_fin", (object)fechaFin ?? DBNull.Value);

                var outParam = new SqlParameter("@tarifa_id", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outParam);

                cn.Open();
                cmd.ExecuteNonQuery();
                return (int)outParam.Value;
            }
        }

        public void AgregarCargoFijo(int tarifaId, decimal monto, decimal kwhMin, decimal kwhMax)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("dbo.sp_Tarifas_AgregarCargoFijo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@tarifa_id", tarifaId);
                cmd.Parameters.AddWithValue("@monto", monto);
                cmd.Parameters.AddWithValue("@kwh_min", kwhMin);
                cmd.Parameters.AddWithValue("@kwh_max", kwhMax);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void AgregarBloque(int tarifaId, decimal kwhMin, decimal kwhMax, decimal precio)
        {
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("dbo.sp_Tarifas_AgregarBloque", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@tarifa_id", tarifaId);
                cmd.Parameters.AddWithValue("@kwh_min", kwhMin);
                cmd.Parameters.AddWithValue("@kwh_max", kwhMax);
                cmd.Parameters.AddWithValue("@precio", precio);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetDetalle(string codigo)
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("dbo.sp_Tarifas_GetDetalle", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@codigo", codigo);

                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}
