using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;



namespace Website_Giay.Services
{
    public static class PasswordService
    {
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(
                password,
                workFactor: 12
            );
        }

        public static bool VerifyPassword(
            string password,
            string hash
        )
        {
            if (string.IsNullOrEmpty(password)
                || string.IsNullOrEmpty(hash))
            {
                return false;
            }

            if (!IsBcryptHash(hash))
            {
                return string.Equals(
                    password,
                    hash,
                    StringComparison.Ordinal
                );
            }

            try
            {
                return BCrypt.Net.BCrypt.Verify(
                    password,
                    hash
                );
            }
            catch (BCrypt.Net.SaltParseException)
            {
                return false;
            }
        }

        private static bool IsBcryptHash(string value)
        {
            return value.StartsWith("$2a$", StringComparison.Ordinal)
                || value.StartsWith("$2b$", StringComparison.Ordinal)
                || value.StartsWith("$2y$", StringComparison.Ordinal);
        }
    }
}
