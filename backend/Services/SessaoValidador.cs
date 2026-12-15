using System.Security.Claims;
using Disc.Api.Context;
using Microsoft.EntityFrameworkCore;

namespace Disc.Api.Services;

/// <summary>
/// Confere, a cada acesso, se o login ainda vale: o usuário precisa estar ativo e a versão de sessão do token
/// precisa ser a atual. Trocar a senha, mudar o login ou inativar o usuário muda a versão e encerra os logins abertos.
/// </summary>
public class SessaoValidador(AppDbContext db)
{
    public const string Claim = "sv";

    public async Task<bool> ValidoAsync(ClaimsPrincipal principal)
    {
        if (!Guid.TryParse(principal.FindFirstValue("uid"), out var id) || !int.TryParse(principal.FindFirstValue(Claim), out var versao))
            return false;
        return await db.Usuarios.AsNoTracking().AnyAsync(u => u.Id == id && u.Ativo && u.VersaoSessao == versao);
    }
}
