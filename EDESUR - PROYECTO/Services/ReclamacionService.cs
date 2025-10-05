using EDESUR___PROYECTO.Data;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDESUR___PROYECTO.Services
{
    public class ReclamacionService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(ReclamacionService));
        private readonly ReclamacionRepository _repo;

        public ReclamacionService(ReclamacionRepository repo) => _repo = repo;

        public long Abrir(int usuarioId, string tipo, string canal, string descripcion, long? facturaId)
        {
            if (string.IsNullOrWhiteSpace(tipo) || string.IsNullOrWhiteSpace(canal))
                throw new ArgumentException("Tipo y canal son requeridos.");

            var id = _repo.Abrir(usuarioId, tipo, canal, descripcion, facturaId);
            log.Info($"Reclamación abierta: {id} U={usuarioId} Tipo={tipo} Canal={canal}");
            return id;
        }
    }
}