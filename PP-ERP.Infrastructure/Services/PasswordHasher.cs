using Microsoft.AspNetCore.Identity;
using PP_ERP.Application.Interfaces;
using PP_ERP.Domain.Entities;
using System.Security.Cryptography;
using System.Text;

namespace PP_ERP.Infrastructure.Services
{
    /// <summary>
    /// PBKDF2 password hashing via ASP.NET Core Identity's PasswordHasher (V3 format: HMAC-SHA512, 100k iterations, random salt).
    /// </summary>
    public class PasswordHasher : IPasswordHasher
    {
        private readonly PasswordHasher<SYS_USER> _hasher = new();

        public string Hash(string password)
        {
            return _hasher.HashPassword(null!, password);
        }

        public bool Verify(string storedPassword, string password, out bool needsRehash)
        {
            needsRehash = false;

            if (string.IsNullOrEmpty(storedPassword) || string.IsNullOrEmpty(password)) return false;

            if (IsIdentityHash(storedPassword))
            {
                var result = _hasher.VerifyHashedPassword(null!, storedPassword, password);
                needsRehash = result == PasswordVerificationResult.SuccessRehashNeeded;
                return result != PasswordVerificationResult.Failed;
            }

            // Legacy row saved before hashing was introduced: compare plain text in constant time,
            // then ask the caller to replace it with a hash.
            var match = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(storedPassword),
                Encoding.UTF8.GetBytes(password));

            needsRehash = match;
            return match;
        }

        private static bool IsIdentityHash(string value)
        {
            // Identity hashes are base64 and start with a format marker byte (0x00 = V2, 0x01 = V3)
            var buffer = new byte[value.Length];
            if (!Convert.TryFromBase64String(value, buffer, out var written) || written < 1 + 16 + 32) return false;
            return buffer[0] == 0x01 || (buffer[0] == 0x00 && written == 1 + 16 + 32);
        }
    }
}
