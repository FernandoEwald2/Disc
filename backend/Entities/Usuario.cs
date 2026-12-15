namespace Disc.Api.Entities;

/// <summary>Usuário que acessa o painel administrativo (RH / administrador).</summary>
public class Usuario : EntityBase
{
    public string Nome { get; set; } = null!;
    public string Login { get; set; } = null!;
    public string Email { get; set; } = null!;

    /// <summary>Hash BCrypt da senha (o salt fica embutido no próprio hash).</summary>
    public string SenhaHash { get; set; } = null!;

    /// <summary>Hash SHA-256 do código de recuperação de senha enviado por e-mail (uso único).</summary>
    public string? RecuperacaoHash { get; set; }
    public DateTime? RecuperacaoExpiraEm { get; set; }

    /// <summary>Muda ao trocar a senha, o login ou ao inativar; os tokens com a versão antiga deixam de valer.</summary>
    public int VersaoSessao { get; set; }

    public ICollection<UsuarioPerfil> Perfis { get; set; } = new List<UsuarioPerfil>();
}

/// <summary>Perfil de acesso (papel). "admin" e "rh" são criados automaticamente.</summary>
public class Perfil : EntityBase
{
    public string Nome { get; set; } = null!;
    public string? Descricao { get; set; }
}

public class UsuarioPerfil
{
    public Guid UsuarioId { get; set; }
    public Guid PerfilId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public Perfil Perfil { get; set; } = null!;
}

/// <summary>Nomes dos perfis usados nas regras de autorização.</summary>
public static class PerfisSistema
{
    public const string Admin = "admin";
    public const string Rh = "rh";
    public const string AdminOuRh = Admin + "," + Rh;
}
