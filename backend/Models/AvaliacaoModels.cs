using System.ComponentModel.DataAnnotations;

namespace Disc.Api.Models;

public class AvaliacaoCriarRequest
{
    [Required(ErrorMessage = "Informe o colaborador.")]
    public Guid? ColaboradorId { get; set; }

    /// <summary>Validade do link em dias (padrão da configuração).</summary>
    [Range(1, 90, ErrorMessage = "A validade deve ficar entre 1 e 90 dias.")]
    public int? DiasValidade { get; set; }

    /// <summary>Envia o convite por e-mail ao criar. Se o envio falhar, a avaliação é criada e ConviteEnviadoEm volta nulo.</summary>
    public bool EnviarEmail { get; set; }
}

public class AvaliacaoFiltro : FiltroPaginado
{
    public string? Status { get; set; }
    public Guid? EmpresaId { get; set; }
    public Guid? DepartamentoId { get; set; }
    public Guid? ColaboradorId { get; set; }
    public string? Perfil { get; set; }
}

public record AvaliacaoResponse(Guid Id, Guid ColaboradorId, string ColaboradorNome, string ColaboradorEmail,
    string EmpresaNome, string? DepartamentoNome, string? Cargo, string Status, string Token,
    DateTime CriadoEm, DateTime ExpiraEm, DateTime? ConcluidaEm, string? Perfil, DateTime? ConsentimentoEm,
    DateTime? ConviteEnviadoEm, DateTime? LembreteEnviadoEm);

public record FatorResultado(string Fator, string Nome, int Pontos, int Percentual);

public record ResultadoDisc(string Perfil, string Titulo, string Resumo, IReadOnlyList<FatorResultado> Fatores,
    IReadOnlyList<string> PontosFortes, IReadOnlyList<string> PontosAtencao, IReadOnlyList<string> ComoComunicar,
    IReadOnlyList<string> Motivadores, string AmbienteIdeal);

public record AvaliacaoDetalheResponse(AvaliacaoResponse Avaliacao, ResultadoDisc? Resultado);

// ---------- Questionário público ----------
public record AlternativaPublica(int Id, string Texto);
public record QuestaoPublica(int Id, int Ordem, IReadOnlyList<AlternativaPublica> Alternativas);
/// <param name="MesesRetencao">Prazo de guarda informado no termo de consentimento (0 = enquanto houver vínculo).</param>
public record QuestionarioResponse(string NomeColaborador, string EmpresaNome, DateTime ExpiraEm, int MesesRetencao, IReadOnlyList<QuestaoPublica> Questoes);

public class RespostaItem
{
    public int QuestaoId { get; set; }
    public int MaisAlternativaId { get; set; }
    public int MenosAlternativaId { get; set; }
}

public class ResponderRequest
{
    [Required] public List<RespostaItem> Respostas { get; set; } = [];

    /// <summary>O avaliado aceitou o termo de consentimento (LGPD). Obrigatório.</summary>
    public bool Consentimento { get; set; }
}

// ---------- Dashboard ----------
public record ContagemPerfil(string Fator, string Nome, int Total);

public record ResumoDepartamento(Guid? DepartamentoId, string Departamento, string Empresa, int Avaliados, int D, int I, int S, int C, int Equilibrado);

public record DashboardResponse(int Colaboradores, int Empresas, int AvaliacoesPendentes, int AvaliacoesConcluidas,
    int ConcluidasUltimos30Dias, IReadOnlyList<ContagemPerfil> DistribuicaoPerfis,
    IReadOnlyList<ResumoDepartamento> PorDepartamento, IReadOnlyList<AvaliacaoResponse> UltimasConcluidas);
