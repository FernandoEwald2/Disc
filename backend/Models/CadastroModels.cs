using System.ComponentModel.DataAnnotations;

namespace Disc.Api.Models;

// ---------- Usuários ----------
public class UsuarioRequest
{
    [Required(ErrorMessage = "Informe o nome."), StringLength(150)]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Informe o login."), StringLength(100)]
    [RegularExpression(@"^[a-zA-Z0-9._-]+$", ErrorMessage = "O login aceita apenas letras, números, ponto, hífen e sublinhado.")]
    public string Login { get; set; } = "";

    [Required(ErrorMessage = "Informe o e-mail."), EmailAddress(ErrorMessage = "E-mail inválido."), StringLength(150)]
    public string Email { get; set; } = "";

    /// <summary>Obrigatória na criação. Na edição, vazia mantém a senha atual.</summary>
    public string? Senha { get; set; }

    public List<Guid> PerfilIds { get; set; } = [];
}

public record UsuarioResponse(Guid Id, string Nome, string Login, string Email, bool Ativo, DateTime CriadoEm,
    IReadOnlyList<Guid> PerfilIds, IReadOnlyList<string> Perfis);

// ---------- Perfis ----------
public class PerfilRequest
{
    [Required(ErrorMessage = "Informe o nome."), StringLength(50)]
    public string Nome { get; set; } = "";

    [StringLength(500)]
    public string? Descricao { get; set; }
}

public record PerfilResponse(Guid Id, string Nome, string? Descricao, bool Ativo, DateTime CriadoEm, bool Sistema);

// ---------- Empresas ----------
public class EmpresaRequest
{
    [Required(ErrorMessage = "Informe o nome."), StringLength(150)]
    public string Nome { get; set; } = "";

    /// <summary>CNPJ com ou sem máscara.</summary>
    public string? Cnpj { get; set; }
}

public record EmpresaResponse(Guid Id, string Nome, string? Cnpj, bool Ativo, DateTime CriadoEm, int TotalDepartamentos, int TotalColaboradores);

// ---------- Departamentos ----------
public class DepartamentoRequest
{
    [Required(ErrorMessage = "Informe a empresa.")]
    public Guid? EmpresaId { get; set; }

    [Required(ErrorMessage = "Informe o nome."), StringLength(100)]
    public string Nome { get; set; } = "";
}

public record DepartamentoResponse(Guid Id, Guid EmpresaId, string EmpresaNome, string Nome, bool Ativo, DateTime CriadoEm);

// ---------- Colaboradores ----------
public class ColaboradorRequest
{
    [Required(ErrorMessage = "Informe a empresa.")]
    public Guid? EmpresaId { get; set; }

    public Guid? DepartamentoId { get; set; }

    [Required(ErrorMessage = "Informe o nome."), StringLength(150)]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Informe o e-mail."), EmailAddress(ErrorMessage = "E-mail inválido."), StringLength(150)]
    public string Email { get; set; } = "";

    /// <summary>
    /// CPF com ou sem máscara. Na edição: null mantém o atual, vazio remove.
    /// </summary>
    public string? Cpf { get; set; }

    [StringLength(20)] public string? Telefone { get; set; }
    [StringLength(100)] public string? Cargo { get; set; }

    [Required] public string Tipo { get; set; } = "Colaborador";
}

public class ColaboradorFiltro : FiltroPaginado
{
    public Guid? EmpresaId { get; set; }
    public Guid? DepartamentoId { get; set; }
    public string? Tipo { get; set; }
}

/// <summary>O CPF nunca é devolvido completo (regra de dados sensíveis).</summary>
public record ColaboradorResponse(Guid Id, Guid EmpresaId, string EmpresaNome, Guid? DepartamentoId, string? DepartamentoNome,
    string Nome, string Email, string? CpfMascarado, string? Telefone, string? Cargo, string Tipo, bool Ativo, DateTime CriadoEm,
    string? UltimoPerfil, DateTime? UltimaAvaliacaoEm, DateTime? AnonimizadoEm);
