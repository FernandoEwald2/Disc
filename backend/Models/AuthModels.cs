using System.ComponentModel.DataAnnotations;

namespace Disc.Api.Models;

public class LoginRequest
{
    [Required(ErrorMessage = "Informe o usuário.")]
    public string Login { get; set; } = "";

    [Required(ErrorMessage = "Informe a senha.")]
    public string Senha { get; set; } = "";
}

public record LoginResponse(string Token, DateTime ExpiraEm, string Nome, string Login, IReadOnlyList<string> Perfis);

public class RecuperarSenhaRequest
{
    [Required(ErrorMessage = "Informe o usuário ou o e-mail."), MaxLength(150)]
    public string LoginOuEmail { get; set; } = "";
}

public class RedefinirSenhaRequest
{
    [Required, MaxLength(100)] public string Token { get; set; } = "";

    [Required, MinLength(8, ErrorMessage = "A nova senha deve ter pelo menos 8 caracteres.")]
    public string NovaSenha { get; set; } = "";
}

/// <summary>O que está disponível nesta instalação (público, usado pelas telas).</summary>
public record RecursosResponse(bool Email);

public class AlterarSenhaRequest
{
    [Required] public string SenhaAtual { get; set; } = "";

    [Required, MinLength(8, ErrorMessage = "A nova senha deve ter pelo menos 8 caracteres.")]
    public string NovaSenha { get; set; } = "";
}
