using Disc.Api.Models;
using Disc.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Disc.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService auth, IEnvioEmail envio) : ControllerBase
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

    /// <summary>Recursos disponíveis nesta instalação (ex.: se o envio de e-mail está configurado).</summary>
    [AllowAnonymous]
    [HttpGet("recursos")]
    public RecursosResponse Recursos() => new(envio.Ativo);

    /// <summary>Envia por e-mail o link para criar uma nova senha. Responde igual mesmo que a conta não exista.</summary>
    [AllowAnonymous, EnableRateLimiting("login")]
    [HttpPost("recuperar-senha")]
    public async Task<IActionResult> RecuperarSenha(RecuperarSenhaRequest request)
    {
        await auth.RecuperarSenhaAsync(request);
        return NoContent();
    }

    /// <summary>Cria a nova senha com o código recebido por e-mail (uso único).</summary>
    [AllowAnonymous, EnableRateLimiting("login")]
    [HttpPost("redefinir-senha")]
    public async Task<IActionResult> RedefinirSenha(RedefinirSenhaRequest request)
    {
        await auth.RedefinirSenhaAsync(request);
        return NoContent();
    }

    /// <summary>Altera a senha do usuário logado. Os outros logins dele são encerrados; este recebe um token novo.</summary>
    [Authorize]
    [HttpPost("alterar-senha")]
    public async Task<LoginResponse> AlterarSenha(AlterarSenhaRequest request) =>
        await auth.AlterarSenhaAsync(User.Identity!.Name!, request);
}
