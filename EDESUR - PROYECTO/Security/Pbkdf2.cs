using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EDESUR___PROYECTO.Security
{
    public static  class Pbkdf2
    {
        public const int DefaultIterations = 50000;
        public const int OutputLenBytes = 32; // 256 bits

        /// <summary>
        /// Genera un salt criptográficamente seguro.
        /// </summary>
        public static byte[] GenerateSalt(int size = OutputLenBytes)
        {
            if (size <= 0) throw new ArgumentOutOfRangeException("size");
            var salt = new byte[size];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        /// <summary>
        /// Deriva una clave usando PBKDF2-HMAC-SHA256 (RFC 8018).
        /// dkLen = OutputLenBytes (32) por defecto.
        /// </summary>
        public static byte[] Derive(string password, byte[] salt, int iterations = DefaultIterations, int dkLen = OutputLenBytes)
        {
            if (password == null) throw new ArgumentNullException("password");
            if (salt == null || salt.Length == 0) throw new ArgumentException("Salt inválido", "salt");
            if (iterations <= 0) throw new ArgumentOutOfRangeException("iterations");
            if (dkLen <= 0) throw new ArgumentOutOfRangeException("dkLen");

            // Implementación PBKDF2 con HMACSHA256 (sin Rfc2898DeriveBytes SHA256)
            byte[] pwdBytes = Encoding.UTF8.GetBytes(password);
            using (var hmac = new HMACSHA256(pwdBytes))
            {
                int hLen = hmac.HashSize / 8; // 32
                int l = (int)Math.Ceiling((double)dkLen / hLen);
                int r = dkLen - (l - 1) * hLen;

                byte[] dk = new byte[dkLen];
                byte[] U_prev = new byte[hLen];
                byte[] T = new byte[hLen];

                // Buffer: salt || INT(i) (big-endian)
                byte[] saltInt = new byte[salt.Length + 4];

                Buffer.BlockCopy(salt, 0, saltInt, 0, salt.Length);

                for (int i = 1; i <= l; i++)
                {
                    // INT(i) en big-endian
                    saltInt[salt.Length + 0] = (byte)((i >> 24) & 0xff);
                    saltInt[salt.Length + 1] = (byte)((i >> 16) & 0xff);
                    saltInt[salt.Length + 2] = (byte)((i >> 8) & 0xff);
                    saltInt[salt.Length + 3] = (byte)(i & 0xff);

                    // U1 = PRF(pwd, salt||INT(i))
                    U_prev = hmac.ComputeHash(saltInt);
                    Buffer.BlockCopy(U_prev, 0, T, 0, hLen);

                    // U2..Uc
                    for (int j = 2; j <= iterations; j++)
                    {
                        U_prev = hmac.ComputeHash(U_prev);
                        // T = T XOR U_prev
                        for (int k = 0; k < hLen; k++)
                            T[k] ^= U_prev[k];
                    }

                    // Copiar a dk
                    int offset = (i - 1) * hLen;
                    int toCopy = (i == l) ? r : hLen;
                    Buffer.BlockCopy(T, 0, dk, offset, toCopy);
                }

                // Limpieza de buffers sensibles
                Array.Clear(pwdBytes, 0, pwdBytes.Length);
                Array.Clear(U_prev, 0, U_prev.Length);
                Array.Clear(T, 0, T.Length);
                Array.Clear(saltInt, 0, saltInt.Length);

                return dk;
            }
        }

        /// <summary>
        /// Verifica password contra hash almacenado (tiempo constante).
        /// </summary>
        public static bool Verify(string password, byte[] salt, int iterations, byte[] storedHash)
        {
            var derived = Derive(password, salt, iterations, storedHash != null ? storedHash.Length : OutputLenBytes);
            return ConstantTimeEquals(derived, storedHash);
        }

        /// <summary>
        /// Comparación tiempo-constante.
        /// </summary>
        public static bool ConstantTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}