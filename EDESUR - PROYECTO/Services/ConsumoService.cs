using EDESUR___PROYECTO.Data;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDESUR___PROYECTO.Services
{
    public class ConsumoService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ConsumoService));
        private readonly ConsumoRepository _repo;

        public ConsumoService(ConsumoRepository repo) => _repo = repo;

        public long RegistrarLectura(int usuarioId, string periodo, string medidor,
                                     int lecturaAnterior, int lecturaActual,
                                     DateTime fechaLectura, string observacion)
        {
            if (string.IsNullOrWhiteSpace(periodo) || periodo.Length != 6)
                throw new ArgumentException("Período inválido. Usa YYYYMM.");

            if (lecturaActual < lecturaAnterior)
                log.Warn($"Lectura actual < lectura anterior (U:{usuarioId}, P:{periodo}).");

            var id = _repo.RegistrarLectura(usuarioId, periodo, medidor, lecturaAnterior, lecturaActual, fechaLectura, observacion);
            log.Info($"Consumo registrado: {id} U={usuarioId} P={periodo}");
            return id;
        }
    }
}