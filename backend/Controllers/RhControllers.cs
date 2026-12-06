using Disc.Api.Entities;
using Disc.Api.Models;
using Disc.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Disc.Api.Controllers;

[ApiController]
[Route("api/empresas")]
[Authorize(Roles = PerfisSistema.AdminOuRh)]
public class EmpresasController(EmpresaService service) : ControllerBase
{
    [HttpGet]
    public async Task<List<EmpresaResponse>> Listar([FromQuery] string? busca, [FromQuery] bool? ativo) => await service.ListarAsync(busca, ativo);

    [HttpPost]
    public async Task<IActionResult> Criar(EmpresaRequest request) => StatusCode(201, await service.CriarAsync(request));

    [HttpPut("{id:guid}")]
    public async Task<EmpresaResponse> Atualizar(Guid id, EmpresaRequest request) => await service.AtualizarAsync(id, request);

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusRequest request)
    {
        await service.AlterarStatusAsync(id, request.Ativo);
        return NoContent();
    }
}

[ApiController]
[Route("api/departamentos")]
[Authorize(Roles = PerfisSistema.AdminOuRh)]
public class DepartamentosController(DepartamentoService service) : ControllerBase
{
    [HttpGet]
    public async Task<List<DepartamentoResponse>> Listar([FromQuery] Guid? empresaId, [FromQuery] string? busca, [FromQuery] bool? ativo) =>
        await service.ListarAsync(empresaId, busca, ativo);

    [HttpPost]
    public async Task<IActionResult> Criar(DepartamentoRequest request) => StatusCode(201, await service.CriarAsync(request));

    [HttpPut("{id:guid}")]
    public async Task<DepartamentoResponse> Atualizar(Guid id, DepartamentoRequest request) => await service.AtualizarAsync(id, request);

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusRequest request)
    {
        await service.AlterarStatusAsync(id, request.Ativo);
        return NoContent();
    }
}

[ApiController]
[Route("api/colaboradores")]
[Authorize(Roles = PerfisSistema.AdminOuRh)]
public class ColaboradoresController(ColaboradorService service) : ControllerBase
{
    [HttpGet]
    public async Task<PagedResponse<ColaboradorResponse>> Listar([FromQuery] ColaboradorFiltro filtro) => await service.ListarAsync(filtro);

    [HttpGet("{id:guid}")]
    public async Task<ColaboradorResponse> Obter(Guid id) => await service.ObterAsync(id);

    [HttpPost]
    public async Task<IActionResult> Criar(ColaboradorRequest request)
    {
        var colaborador = await service.CriarAsync(request);
        return CreatedAtAction(nameof(Obter), new { id = colaborador.Id }, colaborador);
    }

    [HttpPut("{id:guid}")]
    public async Task<ColaboradorResponse> Atualizar(Guid id, ColaboradorRequest request) => await service.AtualizarAsync(id, request);

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusRequest request)
    {
        await service.AlterarStatusAsync(id, request.Ativo);
        return NoContent();
    }
}

[ApiController]
[Route("api/avaliacoes")]
[Authorize(Roles = PerfisSistema.AdminOuRh)]
public class AvaliacoesController(AvaliacaoService service) : ControllerBase
{
    [HttpGet]
    public async Task<PagedResponse<AvaliacaoResponse>> Listar([FromQuery] AvaliacaoFiltro filtro) => await service.ListarAsync(filtro);

    /// <summary>Detalhe com o resultado DISC interpretado (quando concluída).</summary>
    [HttpGet("{id:guid}")]
    public async Task<AvaliacaoDetalheResponse> Obter(Guid id) => await service.ObterDetalheAsync(id);

    /// <summary>Gera uma avaliação e o link público para o colaborador responder.</summary>
    [HttpPost]
    public async Task<IActionResult> Criar(AvaliacaoCriarRequest request)
    {
        var avaliacao = await service.CriarAsync(request, User.Identity!.Name!);
        return CreatedAtAction(nameof(Obter), new { id = avaliacao.Id }, avaliacao);
    }

    [HttpPost("{id:guid}/cancelar")]
    public async Task<IActionResult> Cancelar(Guid id)
    {
        await service.CancelarAsync(id);
        return NoContent();
    }
}

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = PerfisSistema.AdminOuRh)]
public class DashboardController(DashboardService service) : ControllerBase
{
    [HttpGet]
    public async Task<DashboardResponse> Obter() => await service.ObterAsync();
}
