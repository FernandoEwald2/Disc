using System.Security.Cryptography;
using System.Text;
using Disc.Api.Entities;
using Disc.Api.Models;
using Disc.Api.Repositories;

namespace Disc.Api.Services;

public class AuthService(UsuarioRepository usuarios, JwtTokenService jwt, IEnvioEmail envio, ModelosEmail modelos, FilaEmail fila, TimeProvider relogio)
{
    private const int MinutosRecuperacao = 30;
    private const int MinutosEntrePedidos = 2;

    private DateTime Agora => relogio.GetUtcNow().UtcDateTime;

    /// <summary>Retorna null quando usuário/senha são inválidos ou o usuário está inativo.</summary>
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var usuario = await usuarios.ObterPorLoginAsync(request.Login.Trim());
        if (usuario is null || !usuario.Ativo || !SenhaHelper.Verificar(request.Senha, usuario.SenhaHash))
            return null;
        return Sessao(usuario);
    }

    private LoginResponse Sessao(Usuario usuario)
    {
        var perfis = usuario.Perfis.Where(p => p.Perfil.Ativo).Select(p => p.Perfil.Nome.ToLowerInvariant()).ToList();
        var (token, expiraEm) = jwt.Gerar(usuario, perfis);
        return new LoginResponse(token, expiraEm, usuario.Nome, usuario.Login, perfis);
    }

    /// <summary>Troca a senha, encerra os outros logins do usuário e devolve um login novo para quem trocou.</summary>
    public async Task<LoginResponse> AlterarSenhaAsync(string login, AlterarSenhaRequest request)
    {
        var usuario = await usuarios.ObterPorLoginAsync(login) ?? throw new NaoEncontradoException();
        if (!SenhaHelper.Verificar(request.SenhaAtual, usuario.SenhaHash))
            throw new RegraNegocioException("Senha atual incorreta.");
        SenhaHelper.ValidarForca(request.NovaSenha);
        TrocarSenha(usuario, request.NovaSenha);
        await usuarios.SalvarAsync();
        return Sessao(usuario);
    }

    /// <summary>
    /// Envia o link para criar uma nova senha. Não informa se a conta existe: quem chama recebe sempre a mesma resposta.
    /// </summary>
    public async Task RecuperarSenhaAsync(RecuperarSenhaRequest request)
    {
        if (!envio.Ativo) throw new RegraNegocioException("A recuperação por e-mail não está configurada. Procure o administrador do sistema.");

        var usuario = await usuarios.ObterPorLoginOuEmailAsync(request.LoginOuEmail.Trim());
        if (usuario is null || !usuario.Ativo) return;

        // Evita encher a caixa de entrada de alguém com pedidos repetidos
        var ultimoPedido = usuario.RecuperacaoExpiraEm?.AddMinutes(-MinutosRecuperacao);
        if (ultimoPedido > Agora.AddMinutes(-MinutosEntrePedidos)) return;

        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        usuario.RecuperacaoHash = HashToken(token);
        usuario.RecuperacaoExpiraEm = Agora.AddMinutes(MinutosRecuperacao);
        await usuarios.SalvarAsync();
        fila.Adicionar(modelos.RecuperarSenha(usuario, token, MinutosRecuperacao));
    }

    public async Task RedefinirSenhaAsync(RedefinirSenhaRequest request)
    {
        var usuario = await usuarios.ObterPorRecuperacaoAsync(HashToken(request.Token.Trim()));
        if (usuario is null || !usuario.Ativo || usuario.RecuperacaoExpiraEm is not { } expira || expira < Agora)
            throw new RegraNegocioException("Este link é inválido ou já venceu. Peça um novo na tela de login.");

        SenhaHelper.ValidarForca(request.NovaSenha);
        TrocarSenha(usuario, request.NovaSenha);
        await usuarios.SalvarAsync();
        if (envio.Ativo) fila.Adicionar(modelos.SenhaAlterada(usuario));
    }

    /// <summary>Grava a nova senha e invalida qualquer link de recuperação em aberto.</summary>
    private static void TrocarSenha(Usuario usuario, string novaSenha)
    {
        usuario.SenhaHash = SenhaHelper.Gerar(novaSenha);
        usuario.RecuperacaoHash = null;
        usuario.RecuperacaoExpiraEm = null;
        usuario.VersaoSessao++;
    }

    private static string HashToken(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
