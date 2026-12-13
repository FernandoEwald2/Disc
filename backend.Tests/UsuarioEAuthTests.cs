using Disc.Api.Entities;
using Disc.Api.Models;
using Disc.Api.Repositories;
using Disc.Api.Services;

namespace Disc.Tests;

public class UsuarioEAuthTests
{
    private static (UsuarioService Usuarios, AuthService Auth, Perfil Admin, Perfil Rh) Montar(Disc.Api.Context.AppDbContext db)
    {
        var admin = new Perfil { Nome = PerfisSistema.Admin };
        var rh = new Perfil { Nome = PerfisSistema.Rh };
        db.Perfis.AddRange(admin, rh);
        db.SaveChanges();
        var repo = new UsuarioRepository(db);
        return (new UsuarioService(repo, new PerfilRepository(db)), new AuthService(repo, new JwtTokenService(TestHelper.Config()), new EnvioFalso(), new ModelosEmail(TestHelper.Config()), new FilaEmail(), TimeProvider.System), admin, rh);
    }

    private static UsuarioRequest Request(Guid perfilId, string login = "maria", string senha = "Senha123") =>
        new() { Nome = "Maria", Login = login, Email = $"{login}@teste.com", Senha = senha, PerfilIds = [perfilId] };

    [Fact]
    public async Task Senha_e_salva_com_bcrypt_e_login_funciona()
    {
        using var db = TestHelper.NovoContexto();
        var (usuarios, auth, _, rh) = Montar(db);
        await usuarios.CriarAsync(Request(rh.Id));

        var salvo = db.Usuarios.Single();
        Assert.StartsWith("$2", salvo.SenhaHash);
        Assert.DoesNotContain("Senha123", salvo.SenhaHash);

        var login = await auth.LoginAsync(new LoginRequest { Login = "MARIA", Senha = "Senha123" });
        Assert.NotNull(login);
        Assert.Equal(["rh"], login!.Perfis);
        Assert.Null(await auth.LoginAsync(new LoginRequest { Login = "maria", Senha = "errada1" }));
    }

    [Fact]
    public async Task Usuario_inativo_nao_consegue_entrar()
    {
        using var db = TestHelper.NovoContexto();
        var (usuarios, auth, admin, rh) = Montar(db);
        await usuarios.CriarAsync(Request(admin.Id, "chefe"));
        var maria = await usuarios.CriarAsync(Request(rh.Id));

        await usuarios.AlterarStatusAsync(maria.Id, false, "chefe");

        Assert.Null(await auth.LoginAsync(new LoginRequest { Login = "maria", Senha = "Senha123" }));
    }

    [Fact]
    public async Task Rejeita_senha_fraca_e_login_duplicado()
    {
        using var db = TestHelper.NovoContexto();
        var (usuarios, _, _, rh) = Montar(db);

        await Assert.ThrowsAsync<RegraNegocioException>(() => usuarios.CriarAsync(Request(rh.Id, senha: "curta")));
        await Assert.ThrowsAsync<RegraNegocioException>(() => usuarios.CriarAsync(Request(rh.Id, senha: "somenteletras")));

        await usuarios.CriarAsync(Request(rh.Id));
        await Assert.ThrowsAsync<RegraNegocioException>(() => usuarios.CriarAsync(Request(rh.Id)));
    }

    [Fact]
    public async Task Nao_permite_remover_o_ultimo_administrador()
    {
        using var db = TestHelper.NovoContexto();
        var (usuarios, _, admin, rh) = Montar(db);
        var unico = await usuarios.CriarAsync(Request(admin.Id, "chefe"));

        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            usuarios.AtualizarAsync(unico.Id, Request(rh.Id, "chefe", senha: "")));
    }

    [Fact]
    public async Task Nao_permite_inativar_a_si_mesmo()
    {
        using var db = TestHelper.NovoContexto();
        var (usuarios, _, admin, _) = Montar(db);
        var eu = await usuarios.CriarAsync(Request(admin.Id, "chefe"));

        await Assert.ThrowsAsync<RegraNegocioException>(() => usuarios.AlterarStatusAsync(eu.Id, false, "chefe"));
    }

    [Fact]
    public async Task Alterar_senha_exige_senha_atual_correta()
    {
        using var db = TestHelper.NovoContexto();
        var (usuarios, auth, _, rh) = Montar(db);
        await usuarios.CriarAsync(Request(rh.Id));

        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            auth.AlterarSenhaAsync("maria", new AlterarSenhaRequest { SenhaAtual = "errada", NovaSenha = "NovaSenha1" }));
        await auth.AlterarSenhaAsync("maria", new AlterarSenhaRequest { SenhaAtual = "Senha123", NovaSenha = "NovaSenha1" });

        Assert.NotNull(await auth.LoginAsync(new LoginRequest { Login = "maria", Senha = "NovaSenha1" }));
    }
}
