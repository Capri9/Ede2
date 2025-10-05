using System;
using log4net;
using EDESUR___PROYECTO.Data;
using EDESUR___PROYECTO.Security;

namespace EDESUR___PROYECTO.Services
{
    public sealed class AuthResult
    {
        public bool Ok { get; set; }
        public int UsuarioId { get; set; }
        public string Username { get; set; }
        public string Rol { get; set; }
        public string Error { get; set; }
    }

    public class AuthService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(AuthService));
        private readonly AuthRepository _repo;

        public AuthService(AuthRepository repo) => _repo = repo ?? throw new ArgumentNullException(nameof(repo));

        public AuthResult SignIn(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || password == null)
                return new AuthResult { Ok = false, Error = "Usuario/clave requeridos." };

            var row = _repo.GetForLogin(username.Trim());
            if (row == null)
            {
                _repo.RegisterAttempt(username, false);
                return new AuthResult { Ok = false, Error = "Usuario o contraseña no válidos." };
            }

            // Si quieres respetar bloqueo por intentos, puedes chequear estado o locked_until desde SP
            if (!string.Equals(row.Estado, "ACTIVO", StringComparison.OrdinalIgnoreCase))
            {
                _repo.RegisterAttempt(username, false);
                return new AuthResult { Ok = false, Error = "Cuenta inactiva o bloqueada." };
            }

            bool ok = string.Equals(password, row.PasswordPlain); // <=== comparación directa
            try { _repo.RegisterAttempt(username, ok); } catch { /* no bloquear login por error de auditoría */ }

            if (!ok)
            {
                log.Warn($"Login fallido para '{username}'.");
                return new AuthResult { Ok = false, Error = "Usuario o contraseña no válidos." };
            }

            log.Info($"Login OK: {row.Username} ({row.Rol})");
            return new AuthResult
            {
                Ok = true,
                UsuarioId = row.UserId,
                Username = row.Username,
                Rol = row.Rol
            };
        }
    }
}