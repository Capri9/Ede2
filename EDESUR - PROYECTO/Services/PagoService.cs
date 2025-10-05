using EDESUR___PROYECTO.Data;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDESUR___PROYECTO.Services
{
    public class PagoService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(PagoService));
        private readonly PagoRepository _repo;

        public PagoService(PagoRepository repo) => _repo = repo;

        public long Registrar(long facturaId, decimal monto, string medio, string referencia, string observacion)
        {
            if (monto <= 0) throw new ArgumentOutOfRangeException(nameof(monto), "El monto debe ser > 0.");

            var id = _repo.Registrar(facturaId, monto, medio, referencia, observacion);
            log.Info($"Pago registrado: {id} F={facturaId} M={monto}");
            return id;
        }
    }
}