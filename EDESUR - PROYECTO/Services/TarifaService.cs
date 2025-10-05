using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDESUR___PROYECTO.Services
{
    public class TarifaService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(TarifaService));
        private readonly string _cs;

        public TarifaService(string connectionString) => _cs = connectionString;

        /// <summary>
        /// Lista tarifas vigentes para una fecha (usa sp_Tarifas_Listar).
        /// </summary>
        public DataTable ListarVigentes(string codigo, DateTime fecha)
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("dbo.sp_Tarifas_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@codigo", (object)codigo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@fecha", fecha);

                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        /// <summary>
        /// Devuelve un DataSet con: [0]=header tarifa, [1]=cargo fijo, [2]=energía, [3]=demanda
        /// (usa sp_Tarifas_GetDetalle @tarifa_id)
        /// </summary>
        public DataSet GetDetalle(int tarifaId)
        {
            var ds = new DataSet();
            using (var cn = new SqlConnection(_cs))
            using (var cmd = new SqlCommand("dbo.sp_Tarifas_GetDetalle", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@tarifa_id", tarifaId);
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(ds);
                }
            }
            return ds;
        }
    }
}
