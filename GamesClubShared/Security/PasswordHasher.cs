using System.Security.Cryptography;
using System.Text;

namespace GamesClubShared.Security
{
    /// <summary>تجزئة بطيئة بملح عشوائي لكل كلمة مرور.</summary>
    public static class PasswordHasher
    {
        private const int Iterations = 600_000;
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const string Prefix = "PBKDF2";

        // الملح القديم: للتحقق من الحسابات القديمة فقط ثم ترقيتها
        private const string LegacySalt = "GamesClub_Salt_2026";

        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

            return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public static bool Verify(string password, string stored, out bool needsUpgrade)
        {
            needsUpgrade = false;
            string[] parts = stored.Split('$');

            if (parts.Length == 4 && parts[0] == Prefix)
            {
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);
                byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
                    password, salt, int.Parse(parts[1]), HashAlgorithmName.SHA256, expected.Length);

                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }

            string legacy = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(password + LegacySalt)));

            needsUpgrade = legacy == stored;
            return needsUpgrade;
        }
    }
}