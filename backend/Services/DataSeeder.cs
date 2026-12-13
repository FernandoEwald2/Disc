using System.Security.Cryptography;
using Disc.Api.Context;
using Disc.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Disc.Api.Services;

/// <summary>
/// Executado na subida da API: aplica migrations, garante os perfis do sistema e o primeiro administrador.
/// </summary>
public static class DataSeeder
{
    /// <summary>E-mail do administrador inicial: sem ADMIN_EMAIL, fica um fictício e a recuperação de senha não funciona para ele.</summary>
    private static string EmailInicial() =>
        Environment.GetEnvironmentVariable("ADMIN_EMAIL") is { Length: > 0 } email ? email.Trim().ToLowerInvariant() : "admin@disc.local";

    public static async Task ExecutarAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DataSeeder");

        await db.Database.MigrateAsync();

        foreach (var (nome, descricao) in new[] { (PerfisSistema.Admin, "Acesso total ao sistema"), (PerfisSistema.Rh, "Gestão de colaboradores e avaliações DISC") })
            if (!await db.Perfis.AnyAsync(p => p.Nome == nome))
                db.Perfis.Add(new Perfil { Nome = nome, Descricao = descricao });
        await db.SaveChangesAsync();

        if (await db.Usuarios.AnyAsync()) return;

        var senha = Environment.GetEnvironmentVariable("ADMIN_SENHA_INICIAL") ?? config["Seed:AdminSenha"];
        var gerada = string.IsNullOrWhiteSpace(senha);
        if (gerada) senha = "Disc" + Convert.ToHexString(RandomNumberGenerator.GetBytes(4)).ToLowerInvariant() + "9";

        var admin = await db.Perfis.FirstAsync(p => p.Nome == PerfisSistema.Admin);
        var usuario = new Usuario { Nome = "Administrador", Login = "admin", Email = EmailInicial(), SenhaHash = SenhaHelper.Gerar(senha!) };
        usuario.Perfis.Add(new UsuarioPerfil { Usuario = usuario, Perfil = admin });
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();

        if (gerada)
            logger.LogWarning("Usuário inicial criado. Login: admin | Senha: {Senha} (altere após o primeiro acesso)", senha);
        else
            logger.LogInformation("Usuário inicial 'admin' criado com a senha definida em ADMIN_SENHA_INICIAL.");
    }
}
