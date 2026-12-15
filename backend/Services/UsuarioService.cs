using Disc.Api.Entities;
using Disc.Api.Models;
using Disc.Api.Repositories;

namespace Disc.Api.Services;

public class UsuarioService(UsuarioRepository usuarios, PerfilRepository perfis)
{
    public async Task<PagedResponse<UsuarioResponse>> ListarAsync(FiltroPaginado filtro)
    {
        var (itens, total) = await usuarios.ListarAsync(filtro);
        return new PagedResponse<UsuarioResponse> { Items = itens.Select(Mapear).ToList(), Page = filtro.Page, PageSize = filtro.PageSize, TotalItems = total };
    }

    public async Task<UsuarioResponse> ObterAsync(Guid id) =>
        Mapear(await usuarios.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Usuário não encontrado."));

    public async Task<UsuarioResponse> CriarAsync(UsuarioRequest request)
    {
        SenhaHelper.ValidarForca(request.Senha);
        await ValidarUnicidadeAsync(request, null);

        var usuario = new Usuario
        {
            Nome = request.Nome.Trim(),
            Login = request.Login.Trim().ToLowerInvariant(),
            Email = request.Email.Trim().ToLowerInvariant(),
            SenhaHash = SenhaHelper.Gerar(request.Senha!),
        };
        await DefinirPerfisAsync(usuario, request.PerfilIds);
        usuarios.Adicionar(usuario);
        await usuarios.SalvarAsync();
        return Mapear(usuario);
    }

    public async Task<UsuarioResponse> AtualizarAsync(Guid id, UsuarioRequest request)
    {
        var usuario = await usuarios.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Usuário não encontrado.");
        await ValidarUnicidadeAsync(request, id);

        usuario.Nome = request.Nome.Trim();
        var novoLogin = request.Login.Trim().ToLowerInvariant();
        if (novoLogin != usuario.Login) usuario.VersaoSessao++; // o token antigo leva o login antigo
        usuario.Login = novoLogin;
        usuario.Email = request.Email.Trim().ToLowerInvariant();
        // Um link de recuperação em aberto não pode valer para os dados antigos
        usuario.RecuperacaoHash = null;
        usuario.RecuperacaoExpiraEm = null;
        if (!string.IsNullOrWhiteSpace(request.Senha))
        {
            SenhaHelper.ValidarForca(request.Senha);
            usuario.SenhaHash = SenhaHelper.Gerar(request.Senha);
            usuario.VersaoSessao++;
        }

        var eraAdmin = usuario.Perfis.Any(p => p.Perfil.Nome == PerfisSistema.Admin);
        await DefinirPerfisAsync(usuario, request.PerfilIds);
        var continuaAdmin = usuario.Perfis.Any(p => p.Perfil.Nome == PerfisSistema.Admin);
        if (eraAdmin && !continuaAdmin && !await usuarios.ExisteAdminAtivoAsync(id))
            throw new RegraNegocioException("O sistema precisa de pelo menos um administrador ativo.");

        await usuarios.SalvarAsync();
        return Mapear(usuario);
    }

    public async Task AlterarStatusAsync(Guid id, bool ativo, string loginAtual)
    {
        var usuario = await usuarios.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Usuário não encontrado.");
        if (!ativo)
        {
            if (string.Equals(usuario.Login, loginAtual, StringComparison.OrdinalIgnoreCase))
                throw new RegraNegocioException("Você não pode inativar o seu próprio usuário.");
            if (!await usuarios.ExisteAdminAtivoAsync(id) && usuario.Perfis.Any(p => p.Perfil.Nome == PerfisSistema.Admin))
                throw new RegraNegocioException("O sistema precisa de pelo menos um administrador ativo.");
        }
        if (usuario.Ativo && !ativo) usuario.VersaoSessao++;
        usuario.Ativo = ativo;
        await usuarios.SalvarAsync();
    }

    private async Task ValidarUnicidadeAsync(UsuarioRequest request, Guid? id)
    {
        if (await usuarios.ExisteLoginAsync(request.Login.Trim(), id)) throw new RegraNegocioException("Já existe um usuário com este login.");
        if (await usuarios.ExisteEmailAsync(request.Email.Trim(), id)) throw new RegraNegocioException("Já existe um usuário com este e-mail.");
    }

    private async Task DefinirPerfisAsync(Usuario usuario, List<Guid> perfilIds)
    {
        var ids = perfilIds.Distinct().ToList();
        if (ids.Count == 0) throw new RegraNegocioException("Selecione pelo menos um perfil.");
        var encontrados = await perfis.ObterPorIdsAsync(ids);
        if (encontrados.Count != ids.Count) throw new RegraNegocioException("Perfil inválido.");

        foreach (var vinculo in usuario.Perfis.Where(v => !ids.Contains(v.PerfilId)).ToList())
            usuario.Perfis.Remove(vinculo);
        foreach (var perfil in encontrados.Where(p => usuario.Perfis.All(v => v.PerfilId != p.Id)))
            usuario.Perfis.Add(new UsuarioPerfil { Usuario = usuario, Perfil = perfil, PerfilId = perfil.Id });
    }

    internal static UsuarioResponse Mapear(Usuario u) => new(u.Id, u.Nome, u.Login, u.Email, u.Ativo, u.CriadoEm,
        u.Perfis.Select(p => p.PerfilId).ToList(), u.Perfis.Select(p => p.Perfil.Nome).OrderBy(n => n).ToList());
}
