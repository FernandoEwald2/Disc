using Disc.Api.Models;
using Disc.Api.Repositories;

namespace Disc.Api.Services;

public class AuthService(UsuarioRepository usuarios, JwtTokenService jwt)
{
    /// <summary>Retorna null quando usuário/senha são inválidos ou o usuário está inativo.</summary>
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var usuario = await usuarios.ObterPorLoginAsync(request.Login.Trim());
        if (usuario is null || !usuario.Ativo || !SenhaHelper.Verificar(request.Senha, usuario.SenhaHash))
            return null;

        var perfis = usuario.Perfis.Where(p => p.Perfil.Ativo).Select(p => p.Perfil.Nome.ToLowerInvariant()).ToList();
        var (token, expiraEm) = jwt.Gerar(usuario, perfis);
        return new LoginResponse(token, expiraEm, usuario.Nome, usuario.Login, perfis);
    }

    public async Task AlterarSenhaAsync(string login, AlterarSenhaRequest request)
    {
        var usuario = await usuarios.ObterPorLoginAsync(login) ?? throw new NaoEncontradoException();
        if (!SenhaHelper.Verificar(request.SenhaAtual, usuario.SenhaHash))
            throw new RegraNegocioException("Senha atual incorreta.");
        SenhaHelper.ValidarForca(request.NovaSenha);
        usuario.SenhaHash = SenhaHelper.Gerar(request.NovaSenha);
        await usuarios.SalvarAsync();
    }
}
