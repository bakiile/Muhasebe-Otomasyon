using System;
using System.Security.Cryptography;
using System.Text;

namespace Otomasyon.Fonksiyonlar
{
    public static class PasswordHelper
    {
        private const string HashPrefix = "$SHA$";

        public static bool IsHashed(string storedPassword)
        {
            return !string.IsNullOrEmpty(storedPassword)
                && storedPassword.StartsWith(HashPrefix, StringComparison.Ordinal);
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return HashPrefix + Convert.ToBase64String(bytes);
            }
        }

        public static bool VerifyPassword(string password, string storedPassword)
        {
            if (string.IsNullOrEmpty(storedPassword))
                return false;

            if (IsHashed(storedPassword))
                return storedPassword == HashPassword(password);

            return storedPassword == password;
        }

        public static bool ShouldMigrate(string storedPassword)
        {
            return !IsHashed(storedPassword);
        }
    }
}
