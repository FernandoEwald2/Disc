using Disc.Api.Models;
using Disc.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Disc.Api.Controllers;

/// <summary>
/// Endpoints públicos usados pelo colaborador para responder o questionário via link (sem login).
/// </summary>
[ApiController]
[Route("api/questionario/{token}")]
[AllowAnonymous, EnableRateLimiting("publico")]
public class QuestionarioController(AvaliacaoService service) : ControllerBase
{
    [HttpGet]
    public async Task<QuestionarioResponse> Obter(string token) => await service.ObterQuestionarioAsync(token);

    [HttpPost]
    public async Task<IActionResult> Responder(string token, ResponderRequest request)
    {
        await service.ResponderAsync(token, request);
        return NoContent();
    }
}
