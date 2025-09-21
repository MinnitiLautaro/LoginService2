using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;

namespace AuthService.Security
{
    public static class PasswordHasher
    {
        public const int SaltSize = 16;     // 128 bits
        public const int HashSize = 32;     // 256 bits
        public const int DefaultIterations = 100_000;

        public static (byte[] Hash, byte[] Salt, int Iterations) HashPassword(string password, int iterations = DefaultIterations)
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                var salt = new byte[SaltSize];
                rng.GetBytes(salt);

                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations)) // HMAC-SHA1
                {
                    var hash = pbkdf2.GetBytes(HashSize);
                    return (hash, salt, iterations);
                }
            }
        }

        public static bool Verify(string password, byte[] salt, int iterations, byte[] expectedHash)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations))
            {
                var computed = pbkdf2.GetBytes(expectedHash.Length);
                return SlowEquals(expectedHash, computed);
            }
        }

        private static bool SlowEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}