namespace backend.Utils
{
    public interface IPasswordVerifier
    {
        bool VerifyPassword(string md5Password, byte[] hash, byte[] salt);
    }
}