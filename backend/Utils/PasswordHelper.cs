using System.Text;
using BCrypt.Net;

namespace backend.Utils
{
    public class PasswordHelper : IPasswordVerifier
    {
        // Converte string MD5 (hex) para texto original (assumindo UTF8)
        private static string Md5HexToText(string md5Hex)
        {
            var bytes = new byte[md5Hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
                bytes[i] = Convert.ToByte(md5Hex.Substring(i * 2, 2), 16);
            return Encoding.UTF8.GetString(bytes);
        }

        public static (byte[] hash, byte[] salt) HashPassword(string md5Password)
        {
            var plainPassword = Md5HexToText(md5Password);
            var saltStr = BCrypt.Net.BCrypt.GenerateSalt();
            var hashStr = BCrypt.Net.BCrypt.HashPassword(plainPassword, saltStr);
            return (Encoding.UTF8.GetBytes(hashStr), Encoding.UTF8.GetBytes(saltStr));
        }

        public bool VerifyPassword(string md5Password, byte[] hash, byte[] salt)
        {
            var plainPassword = Md5HexToText(md5Password);
            var hashStr = Encoding.UTF8.GetString(hash);
            var saltStr = Encoding.UTF8.GetString(salt);
            return BCrypt.Net.BCrypt.Verify(plainPassword, hashStr);
        }
    }
}
