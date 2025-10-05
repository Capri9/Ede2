using EDESUR___PROYECTO.Data;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDESUR___PROYECTO.Services
{
    public class FacturaService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(FacturaService));
        private readonly FacturaRepository _repo;

        public FacturaService(FacturaRepository repo) => _repo = repo;

        public long GenerarDesdeConsumo(int usuarioId, string periodo, string numeroFactura,
                                        DateTime fechaEmision, int diasVencimiento,
                                        decimal cargoFijo, decimal precioKwh, decimal impuestoPct)
        {
            var id = _repo.GenerarDesdeConsumo(usuarioId, periodo, numeroFactura, fechaEmision, diasVencimiento, cargoFijo, precioKwh, impuestoPct);
            log.Info($"Factura generada: {id} U={usuarioId} P={periodo} N={numeroFactura}");
            return id;
        }

        public DataTable ListarPorUsuario(int usuarioId) => _repo.Listar(usuarioId);
    }
}
