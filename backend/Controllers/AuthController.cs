using Disc.Api.Models;
using Disc.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Disc.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService auth) : ControllerBase
{
    /// <summary>Autentica o usuário e devolve o token JWT.</summary>
    [AllowAnonymous, EnableRateLimiting("login")]
    [HttpPost("login")]
    [ProducesResponseType<LoginResponse>(200), ProducesResponseType<ErroResponse>(401)]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var resposta = await auth.LoginAsync(request);
        return resposta is null ? Unauthorized(new ErroResponse("Usuário ou senha inválidos.")) : Ok(resposta);
    }

    /// <summary>Altera a senha do usuário logado.</summary>
    [Authorize]
    [HttpPost("alterar-senha")]
    public async Task<IActionResult> AlterarSenha(AlterarSenhaRequest request)
    {
        await auth.AlterarSenhaAsync(User.Identity!.Name!, request);
        return NoContent();
    }
}
