using Disc.Api.Entities;
using Disc.Api.Models;
using Disc.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Disc.Api.Controllers;

/// <summary>Usuários do painel. Somente administradores.</summary>
[ApiController]
[Route("api/usuarios")]
[Authorize(Roles = PerfisSistema.Admin)]
public class UsuariosController(UsuarioService service) : ControllerBase
{
    [HttpGet]
    public async Task<PagedResponse<UsuarioResponse>> Listar([FromQuery] FiltroPaginado filtro) => await service.ListarAsync(filtro);

    [HttpGet("{id:guid}")]
    public async Task<UsuarioResponse> Obter(Guid id) => await service.ObterAsync(id);

    [HttpPost]
    public async Task<IActionResult> Criar(UsuarioRequest request)
    {
        var usuario = await service.CriarAsync(request);
        return CreatedAtAction(nameof(Obter), new { id = usuario.Id }, usuario);
    }

    [HttpPut("{id:guid}")]
    public async Task<UsuarioResponse> Atualizar(Guid id, UsuarioRequest request) => await service.AtualizarAsync(id, request);

    /// <summary>Ativa ou inativa (delete lógico).</summary>
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusRequest request)
    {
        await service.AlterarStatusAsync(id, request.Ativo, User.Identity!.Name!);
        return NoContent();
    }
}

/// <summary>Perfis de acesso. Somente administradores.</summary>
[ApiController]
[Route("api/perfis")]
[Authorize(Roles = PerfisSistema.Admin)]
public class PerfisController(PerfilService service) : ControllerBase
{
    [HttpGet]
    public async Task<List<PerfilResponse>> Listar() => await service.ListarAsync();

    [HttpPost]
    public async Task<IActionResult> Criar(PerfilRequest request) => StatusCode(201, await service.CriarAsync(request));

    [HttpPut("{id:guid}")]
    public async Task<PerfilResponse> Atualizar(Guid id, PerfilRequest request) => await service.AtualizarAsync(id, request);

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusRequest request)
    {
        await service.AlterarStatusAsync(id, request.Ativo);
        return NoContent();
    }
}
