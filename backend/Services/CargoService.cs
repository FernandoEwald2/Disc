using Disc.Api.Entities;
using Disc.Api.Models;
using Disc.Api.Repositories;

namespace Disc.Api.Services;

/// <summary>Cargos com perfil DISC ideal e a aderência de cada pessoa a eles.</summary>
public class CargoService(CargoRepository cargos, EmpresaRepository empresas, AvaliacaoRepository avaliacoes, DiscRepository disc)
{
    public async Task<List<CargoResponse>> ListarAsync(Guid? empresaId, string? busca, bool? ativo) =>
        (await cargos.ListarAsync(empresaId, busca, ativo)).Select(Mapear).ToList();

    public async Task<CargoResponse> ObterAsync(Guid id) =>
        Mapear(await cargos.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Cargo não encontrado."));

    public async Task<CargoResponse> CriarAsync(CargoRequest request)
    {
        var cargo = new Cargo();
        await Preencher(cargo, request);
        cargos.Adicionar(cargo);
        await cargos.SalvarAsync();
        return Mapear(cargo);
    }

    public async Task<CargoResponse> AtualizarAsync(Guid id, CargoRequest request)
    {
        var cargo = await cargos.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Cargo não encontrado.");
        await Preencher(cargo, request);
        await cargos.SalvarAsync();
        return Mapear(cargo);
    }

    public async Task AlterarStatusAsync(Guid id, bool ativo)
    {
        var cargo = await cargos.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Cargo não encontrado.");
        cargo.Ativo = ativo;
        await cargos.SalvarAsync();
    }

    /// <summary>Pessoas ativas com avaliação concluída, da mais à menos aderente ao cargo (usa a avaliação mais recente).</summary>
    public async Task<RankingResponse> RankingAsync(Guid id, RankingFiltro filtro)
    {
        var cargo = await cargos.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Cargo não encontrado.");
        var total = await disc.ContarQuestoesAsync();
        var ideal = Ideal(cargo);

        var atuais = (await avaliacoes.ListarConcluidasAsync())
            .GroupBy(a => a.ColaboradorId).Select(g => g.First())
            .Where(a => cargo.EmpresaId == null || a.Colaborador.EmpresaId == cargo.EmpresaId)
            .Where(a => filtro.EmpresaId == null || a.Colaborador.EmpresaId == filtro.EmpresaId)
            .Where(a => filtro.DepartamentoId == null || a.Colaborador.DepartamentoId == filtro.DepartamentoId)
            .Where(a => string.IsNullOrWhiteSpace(filtro.Tipo) || a.Colaborador.Tipo == filtro.Tipo);

        var itens = atuais.Select(a =>
            {
                var real = DiscCalculadora.Percentuais(a, total);
                return new RankingItem(a.ColaboradorId, a.Colaborador.Nome, a.Colaborador.Tipo, a.Colaborador.Empresa.Nome,
                    a.Colaborador.Departamento?.Nome, a.Id, a.Perfil!, a.ConcluidaEm!.Value, DiscCalculadora.Aderencia(real, ideal), real);
            })
            .OrderByDescending(i => i.Aderencia).ThenBy(i => i.Nome)
            .ToList();

        return new RankingResponse(Mapear(cargo), itens);
    }

    /// <summary>Aderência de uma avaliação concluída a todos os cargos ativos que valem para a empresa da pessoa.</summary>
    public async Task<List<AderenciaCargo>> AderenciaDaAvaliacaoAsync(Guid avaliacaoId)
    {
        var avaliacao = await avaliacoes.ObterPorIdAsync(avaliacaoId) ?? throw new NaoEncontradoException("Avaliação não encontrada.");
        if (avaliacao.Status != StatusAvaliacao.Concluida) return [];
        var real = DiscCalculadora.Percentuais(avaliacao, await disc.ContarQuestoesAsync());

        return (await cargos.ListarAsync(avaliacao.Colaborador.EmpresaId, null, true))
            .Select(c => new AderenciaCargo(c.Id, c.Nome, c.Empresa?.Nome, DiscCalculadora.PerfilIdeal(Ideal(c)),
                DiscCalculadora.Aderencia(real, Ideal(c)), Ideal(c)))
            .OrderByDescending(a => a.Aderencia).ThenBy(a => a.Nome)
            .ToList();
    }

    private async Task Preencher(Cargo cargo, CargoRequest request)
    {
        Empresa? empresa = null;
        if (request.EmpresaId.HasValue)
            empresa = await empresas.ObterPorIdAsync(request.EmpresaId.Value) ?? throw new RegraNegocioException("Empresa não encontrada.");

        var nome = request.Nome.Trim();
        if (await cargos.ExisteNomeAsync(empresa?.Id, nome, cargo.Id))
            throw new RegraNegocioException("Já existe um cargo com este nome.");
        if (request.IdealD + request.IdealI + request.IdealS + request.IdealC == 0)
            throw new RegraNegocioException("Defina a intensidade de pelo menos um fator.");

        cargo.Empresa = empresa;
        cargo.EmpresaId = empresa?.Id;
        cargo.Nome = nome;
        cargo.Descricao = string.IsNullOrWhiteSpace(request.Descricao) ? null : request.Descricao.Trim();
        cargo.IdealD = request.IdealD;
        cargo.IdealI = request.IdealI;
        cargo.IdealS = request.IdealS;
        cargo.IdealC = request.IdealC;
    }

    private static PercentuaisDisc Ideal(Cargo c) => new(c.IdealD, c.IdealI, c.IdealS, c.IdealC);

    private static CargoResponse Mapear(Cargo c) => new(c.Id, c.EmpresaId, c.Empresa?.Nome, c.Nome, c.Descricao,
        c.IdealD, c.IdealI, c.IdealS, c.IdealC, DiscCalculadora.PerfilIdeal(Ideal(c)), c.Ativo, c.CriadoEm);
}
