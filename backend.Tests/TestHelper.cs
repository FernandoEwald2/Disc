using Disc.Api.Context;
using Disc.Api.Entities;
using Disc.Api.Repositories;
using Disc.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace Disc.Tests;

/// <summary>Cria um contexto em memória com o questionário DISC já carregado.</summary>
public static class TestHelper
{
    public static AppDbContext NovoContexto()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var db = new AppDbContext(options);
        db.Database.EnsureCreated(); // aplica o HasData (questões e alternativas)
        return db;
    }

    public static IConfiguration Config() => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "chave-de-teste-com-mais-de-32-caracteres-123",
            ["Avaliacao:DiasValidadePadrao"] = "7",
            ["App:Url"] = "https://disc.exemplo.com/",
        })
        .Build();

    public static (Empresa Empresa, Departamento Departamento, Colaborador Colaborador) CriarColaborador(AppDbContext db)
    {
        var empresa = new Empresa { Nome = "Empresa Teste" };
        var departamento = new Departamento { Nome = "TI", Empresa = empresa };
        var colaborador = new Colaborador { Nome = "Ana Lima", Email = "ana@teste.com", Empresa = empresa, Departamento = departamento };
        db.AddRange(empresa, departamento, colaborador);
        db.SaveChanges();
        return (empresa, departamento, colaborador);
    }

    public static AvaliacaoService AvaliacaoService(AppDbContext db, TimeProvider? relogio = null, IEnvioEmail? envio = null) =>
        new(new AvaliacaoRepository(db), new ColaboradorRepository(db), new DiscRepository(db), Config(), relogio ?? TimeProvider.System,
            envio ?? new EnvioFalso { Ativo = false }, new ModelosEmail(Config()), NullLogger<AvaliacaoService>.Instance);
}

/// <summary>Guarda os e-mails em vez de enviar; pode simular falha do servidor.</summary>
public class EnvioFalso : IEnvioEmail
{
    public bool Ativo { get; set; } = true;
    public bool Falhar { get; set; }
    public List<MensagemEmail> Enviados { get; } = [];

    public Task EnviarAsync(MensagemEmail mensagem, CancellationToken cancellationToken = default)
    {
        if (Falhar) throw new InvalidOperationException("SMTP fora do ar");
        Enviados.Add(mensagem);
        return Task.CompletedTask;
    }
}

/// <summary>Relógio controlável para testar expiração.</summary>
public class RelogioFixo(DateTimeOffset agora) : TimeProvider
{
    public DateTimeOffset Agora { get; set; } = agora;
    public override DateTimeOffset GetUtcNow() => Agora;
}
