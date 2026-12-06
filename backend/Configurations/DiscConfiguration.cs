using Disc.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Disc.Api.Configurations;

/// <summary>
/// Questionário DISC de escolha forçada: 24 grupos com uma palavra de cada fator.
/// Os dados são criados pela migration (HasData).
/// </summary>
public class DiscQuestaoConfiguration : IEntityTypeConfiguration<DiscQuestao>
{
    // Cada linha: palavra D, palavra I, palavra S, palavra C
    internal static readonly string[][] Grupos =
    [
        ["Decidido", "Comunicativo", "Paciente", "Cuidadoso"],
        ["Ousado", "Entusiasmado", "Leal", "Preciso"],
        ["Competitivo", "Persuasivo", "Calmo", "Analítico"],
        ["Direto", "Sociável", "Prestativo", "Organizado"],
        ["Determinado", "Otimista", "Constante", "Detalhista"],
        ["Assertivo", "Animado", "Tranquilo", "Disciplinado"],
        ["Independente", "Inspirador", "Compreensivo", "Criterioso"],
        ["Corajoso", "Expressivo", "Cooperativo", "Sistemático"],
        ["Firme", "Carismático", "Bom ouvinte", "Perfeccionista"],
        ["Objetivo", "Espontâneo", "Gentil", "Metódico"],
        ["Exigente", "Divertido", "Previsível", "Cauteloso"],
        ["Ambicioso", "Popular", "Equilibrado", "Lógico"],
        ["Enérgico", "Falante", "Conciliador", "Reservado"],
        ["Impaciente", "Impulsivo", "Acomodado", "Crítico"],
        ["Líder", "Motivador", "Apoiador", "Planejador"],
        ["Pioneiro", "Encantador", "Confiável", "Correto"],
        ["Desafiador", "Extrovertido", "Sereno", "Formal"],
        ["Prático", "Criativo", "Dedicado", "Rigoroso"],
        ["Autoconfiante", "Envolvente", "Modesto", "Ponderado"],
        ["Realizador", "Alegre", "Harmonioso", "Exato"],
        ["Arrojado", "Influente", "Persistente", "Diplomático"],
        ["Dominante", "Amigável", "Atencioso", "Investigativo"],
        ["Rápido", "Convincente", "Estável", "Precavido"],
        ["Focado em resultados", "Focado em pessoas", "Focado em harmonia", "Focado em qualidade"],
    ];

    internal static readonly string[] Fatores = ["D", "I", "S", "C"];

    public void Configure(EntityTypeBuilder<DiscQuestao> b)
    {
        b.ToTable("disc_questoes");
        b.Property(x => x.Id).ValueGeneratedNever();
        b.HasMany(x => x.Alternativas).WithOne().HasForeignKey(a => a.QuestaoId).OnDelete(DeleteBehavior.Cascade);
        b.HasData(Grupos.Select((_, i) => new DiscQuestao { Id = i + 1, Ordem = i + 1 }));
    }

    internal static IEnumerable<DiscAlternativa> Alternativas() =>
        Grupos.SelectMany((palavras, i) => palavras.Select((texto, k) => new DiscAlternativa
        {
            Id = (i + 1) * 10 + k + 1,
            QuestaoId = i + 1,
            Texto = texto,
            Fator = Fatores[k],
            // Varia a posição de cada fator para o avaliado não perceber o padrão
            Ordem = (k + i) % 4 + 1,
        }));
}

public class DiscAlternativaConfiguration : IEntityTypeConfiguration<DiscAlternativa>
{
    public void Configure(EntityTypeBuilder<DiscAlternativa> b)
    {
        b.ToTable("disc_alternativas");
        b.Property(x => x.Id).ValueGeneratedNever();
        b.Property(x => x.Texto).IsRequired().HasMaxLength(60);
        b.Property(x => x.Fator).IsRequired().HasMaxLength(1);
        b.HasData(DiscQuestaoConfiguration.Alternativas());
    }
}
