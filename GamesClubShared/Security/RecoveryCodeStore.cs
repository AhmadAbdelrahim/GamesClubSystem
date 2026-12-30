using System.Security.Cryptography;

namespace GamesClubShared.Security
{
    public static class RecoveryCodeStore
    {
        private static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GamesClub");

        private static readonly string FilePath = Path.Combine(Folder, "recovery.hash");

        public static bool Exists => File.Exists(FilePath);

        public static string Create()
        {
            string code = Convert.ToHexString(RandomNumberGenerator.GetBytes(8));
            Directory.CreateDirectory(Folder);
            File.WriteAllText(FilePath, PasswordHasher.Hash(code));
            return code;
        }

        public static bool Verify(string code) => Exists && PasswordHasher.Verify(code, File.ReadAllText(FilePath), out _);
    }
}