
using System.Security.Cryptography;
using System.Text;

namespace ArbayFarmWinForms.Services
{
    internal static class PasswordHasher
    {
        private const int Iterations = 210000;
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const string Prefix = "PBKDF2";

        // Membuat hash password baru
        internal static string Hash(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("Password tidak boleh kosong.");
            }

            var salt = RandomNumberGenerator.GetBytes(SaltSize);

            var hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        // Memeriksa password saat login
        internal static bool Verify(
            string password,
            string storedValue,
            out bool needsUpgrade)
        {
            needsUpgrade = false;

            if (string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(storedValue))
            {
                return false;
            }

            // Memeriksa password lama yang masih berupa plaintext
            if (!storedValue.StartsWith(Prefix + "$", StringComparison.Ordinal))
            {
                needsUpgrade = true;

                return CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(password),
                    Encoding.UTF8.GetBytes(storedValue));
            }

            var parts = storedValue.Split('$');

            if (parts.Length != 4 ||
                parts[0] != Prefix ||
                !int.TryParse(parts[1], out var iterations) ||
                iterations < 1 ||
                iterations > 2000000)
            {
                return false;
            }

            try
            {
                var salt = Convert.FromBase64String(parts[2]);
                var expected = Convert.FromBase64String(parts[3]);

                if (salt.Length != SaltSize || expected.Length != HashSize)
                {
                    return false;
                }

                var actual = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    expected.Length);

                needsUpgrade = iterations < Iterations;

                return CryptographicOperations.FixedTimeEquals(
                    actual,
                    expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
