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
    public class UsuarioService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(UsuarioService));
        private readonly UsuarioRepository _repo;

        public UsuarioService(UsuarioRepository repo) => _repo = repo;

        public int Crear(string nombres, string apellidos, string tipoDoc, string doc,
                         string sexo, DateTime? fechaNac, string email, string telefono,
                         string direccion, string estado = "ACTIVO")
        {
            var usuario = new UsuarioRow
            {
                Nombres = nombres,
                Apellidos = apellidos,
                TipoDocumento = tipoDoc,
                Documento = doc,
                Sexo = sexo,
                FechaNacimiento = fechaNac,
                Email = email,
                Telefono = telefono,
                Direccion = direccion,
                Estado = estado
            };

            int id = _repo.Crear(usuario);
            log.Info($"Usuario creado: {id} {tipoDoc}-{doc}");
            return id;
        }

        public List<UsuarioRow> Listar(string estado = null)
        {
            return _repo.Listar(estado);
        }
    }
}