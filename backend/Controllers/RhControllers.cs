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
public class ColaboradoresController(ColaboradorService service, LgpdService lgpd) : ControllerBase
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

    /// <summary>
    /// LGPD: apaga nome, e-mail, CPF, telefone e as respostas detalhadas, cancela avaliações pendentes e inativa.
    /// O perfil DISC continua só nas estatísticas. Não pode ser desfeito.
    /// </summary>
    [HttpPost("{id:guid}/anonimizar")]
    public async Task<IActionResult> Anonimizar(Guid id)
    {
        await lgpd.AnonimizarAsync(id);
        return NoContent();
    }
}

[ApiController]
[Route("api/avaliacoes")]
[Authorize(Roles = PerfisSistema.AdminOuRh)]
public class AvaliacoesController(AvaliacaoService service, CargoService cargos) : ControllerBase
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

    /// <summary>Aderência da avaliação (concluída) a cada cargo ativo, da maior para a menor.</summary>
    [HttpGet("{id:guid}/aderencia")]
    public async Task<List<AderenciaCargo>> Aderencia(Guid id) => await cargos.AderenciaDaAvaliacaoAsync(id);

    /// <summary>Envia ou reenvia o convite por e-mail (avaliação pendente).</summary>
    [HttpPost("{id:guid}/enviar-convite")]
    public async Task<AvaliacaoResponse> EnviarConvite(Guid id) => await service.EnviarConviteAsync(id);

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

[ApiController]
[Route("api/cargos")]
[Authorize(Roles = PerfisSistema.AdminOuRh)]
public class CargosController(CargoService service) : ControllerBase
{
    /// <summary>Lista os cargos. Com empresaId traz os da empresa e os que valem para todas.</summary>
    [HttpGet]
    public async Task<List<CargoResponse>> Listar([FromQuery] Guid? empresaId, [FromQuery] string? busca, [FromQuery] bool? ativo) =>
        await service.ListarAsync(empresaId, busca, ativo);

    [HttpGet("{id:guid}")]
    public async Task<CargoResponse> Obter(Guid id) => await service.ObterAsync(id);

    [HttpPost]
    public async Task<IActionResult> Criar(CargoRequest request)
    {
        var cargo = await service.CriarAsync(request);
        return CreatedAtAction(nameof(Obter), new { id = cargo.Id }, cargo);
    }

    [HttpPut("{id:guid}")]
    public async Task<CargoResponse> Atualizar(Guid id, CargoRequest request) => await service.AtualizarAsync(id, request);

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> AlterarStatus(Guid id, AlterarStatusRequest request)
    {
        await service.AlterarStatusAsync(id, request.Ativo);
        return NoContent();
    }

    /// <summary>Pessoas avaliadas ordenadas pela aderência ao perfil ideal do cargo.</summary>
    [HttpGet("{id:guid}/ranking")]
    public async Task<RankingResponse> Ranking(Guid id, [FromQuery] RankingFiltro filtro) => await service.RankingAsync(id, filtro);
}
