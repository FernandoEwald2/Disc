namespace Disc.Api.Services;

/// <summary>Hash de senha com BCrypt (salt aleatório embutido no hash).</summary>
public static class SenhaHelper
{
    public const int TamanhoMinimo = 8;

    public static string Gerar(string senha) => BCrypt.Net.BCrypt.HashPassword(senha, workFactor: 11);

    public static bool Verificar(string senha, string hash)
    {
        try { return BCrypt.Net.BCrypt.Verify(senha, hash); }
        catch (BCrypt.Net.SaltParseException) { return false; }
    }

    public static void ValidarForca(string? senha)
    {
        if (string.IsNullOrWhiteSpace(senha) || senha.Length < TamanhoMinimo)
            throw new RegraNegocioException($"A senha deve ter pelo menos {TamanhoMinimo} caracteres.");
        if (!senha.Any(char.IsLetter) || !senha.Any(char.IsDigit))
            throw new RegraNegocioException("A senha deve conter letras e números.");
    }
}
