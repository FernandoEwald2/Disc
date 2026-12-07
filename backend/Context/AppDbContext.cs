using System.Text.RegularExpressions;
using Disc.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Disc.Api.Context;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Perfil> Perfis => Set<Perfil>();
    public DbSet<UsuarioPerfil> UsuarioPerfis => Set<UsuarioPerfil>();
    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Departamento> Departamentos => Set<Departamento>();
    public DbSet<Colaborador> Colaboradores => Set<Colaborador>();
    public DbSet<DiscQuestao> DiscQuestoes => Set<DiscQuestao>();
    public DbSet<DiscAlternativa> DiscAlternativas => Set<DiscAlternativa>();
    public DbSet<Avaliacao> Avaliacoes => Set<Avaliacao>();
    public DbSet<AvaliacaoResposta> AvaliacaoRespostas => Set<AvaliacaoResposta>();
    public DbSet<Cargo> Cargos => Set<Cargo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        AplicarSnakeCaseEUtc(modelBuilder);
    }

    /// <summary>
    /// Convenção do projeto: nomes em snake_case no banco e DateTime sempre em UTC.
    /// </summary>
    private static void AplicarSnakeCaseEUtc(ModelBuilder modelBuilder)
    {
        var utc = new ValueConverter<DateTime, DateTime>(
            v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            if (entity.GetTableName() is { } tabela && !tabela.Contains('_') && tabela.Any(char.IsUpper))
                entity.SetTableName(SnakeCase(tabela));

            // Chaves Guid são geradas pela aplicação (EntityBase); assim o EF reconhece itens novos em coleções.
            foreach (var pk in entity.FindPrimaryKey()?.Properties ?? [])
                if (pk.ClrType == typeof(Guid)) pk.ValueGenerated = Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.Never;

            foreach (var prop in entity.GetProperties())
            {
                prop.SetColumnName(SnakeCase(prop.Name));
                if (prop.ClrType == typeof(DateTime)) prop.SetValueConverter(utc);
            }
            foreach (var key in entity.GetKeys())
                key.SetName(SnakeCase(key.GetName()!));
            foreach (var fk in entity.GetForeignKeys())
                fk.SetConstraintName(SnakeCase(fk.GetConstraintName()!));
            foreach (var index in entity.GetIndexes())
                index.SetDatabaseName(SnakeCase(index.GetDatabaseName()!));
        }
    }

    private static string SnakeCase(string nome) =>
        Regex.Replace(nome, "([a-z0-9])([A-Z])", "$1_$2").ToLowerInvariant();
}
