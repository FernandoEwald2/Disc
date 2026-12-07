namespace Disc.Api.Entities;

/// <summary>
/// Pessoa avaliada pelo RH (colaborador ou candidato). Não acessa o painel.
/// </summary>
public class Colaborador : EntityBase
{
    public Guid EmpresaId { get; set; }
    public Guid? DepartamentoId { get; set; }
    public string Nome { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Cpf { get; set; }
    public string? Telefone { get; set; }
    public string? Cargo { get; set; }
    public string Tipo { get; set; } = TiposColaborador.Colaborador;

    /// <summary>Quando foi inativado (conta o prazo de retenção da LGPD). Nulo enquanto ativo.</summary>
    public DateTime? InativadoEm { get; set; }

    /// <summary>Quando os dados pessoais foram apagados (LGPD). O perfil continua nas estatísticas.</summary>
    public DateTime? AnonimizadoEm { get; set; }

    public Empresa Empresa { get; set; } = null!;
    public Departamento? Departamento { get; set; }
    public ICollection<Avaliacao> Avaliacoes { get; set; } = new List<Avaliacao>();
}

public static class TiposColaborador
{
    public const string Colaborador = "Colaborador";
    public const string Candidato = "Candidato";
    public static readonly string[] Todos = [Colaborador, Candidato];
}
