using Disc.Api.Entities;
using Disc.Api.Models;
using Disc.Api.Repositories;

namespace Disc.Api.Services;

public class PerfilService(PerfilRepository perfis)
{
    private static readonly string[] PerfisDoSistema = [PerfisSistema.Admin, PerfisSistema.Rh];

    public async Task<List<PerfilResponse>> ListarAsync() => (await perfis.ListarAsync()).Select(Mapear).ToList();

    public async Task<PerfilResponse> CriarAsync(PerfilRequest request)
    {
        var nome = request.Nome.Trim().ToLowerInvariant();
        if (await perfis.ExisteNomeAsync(nome)) throw new RegraNegocioException("Já existe um perfil com este nome.");
        var perfil = new Perfil { Nome = nome, Descricao = request.Descricao?.Trim() };
        perfis.Adicionar(perfil);
        await perfis.SalvarAsync();
        return Mapear(perfil);
    }

    public async Task<PerfilResponse> AtualizarAsync(Guid id, PerfilRequest request)
    {
        var perfil = await perfis.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Perfil não encontrado.");
        var nome = request.Nome.Trim().ToLowerInvariant();
        if (EhDoSistema(perfil) && nome != perfil.Nome)
            throw new RegraNegocioException("Os perfis do sistema (admin e rh) não podem ser renomeados.");
        if (await perfis.ExisteNomeAsync(nome, id)) throw new RegraNegocioException("Já existe um perfil com este nome.");
        perfil.Nome = nome;
        perfil.Descricao = request.Descricao?.Trim();
        await perfis.SalvarAsync();
        return Mapear(perfil);
    }

    public async Task AlterarStatusAsync(Guid id, bool ativo)
    {
        var perfil = await perfis.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Perfil não encontrado.");
        if (!ativo && EhDoSistema(perfil)) throw new RegraNegocioException("Os perfis do sistema não podem ser inativados.");
        perfil.Ativo = ativo;
        await perfis.SalvarAsync();
    }

    private static bool EhDoSistema(Perfil p) => PerfisDoSistema.Contains(p.Nome);

    private static PerfilResponse Mapear(Perfil p) => new(p.Id, p.Nome, p.Descricao, p.Ativo, p.CriadoEm, EhDoSistema(p));
}

public class EmpresaService(EmpresaRepository empresas)
{
    public async Task<List<EmpresaResponse>> ListarAsync(string? busca, bool? ativo) =>
        (await empresas.ListarAsync(busca, ativo)).Select(x => Mapear(x.Empresa, x.Departamentos, x.Colaboradores)).ToList();

    public async Task<EmpresaResponse> CriarAsync(EmpresaRequest request)
    {
        var empresa = new Empresa();
        await Preencher(empresa, request);
        empresas.Adicionar(empresa);
        await empresas.SalvarAsync();
        return Mapear(empresa, 0, 0);
    }

    public async Task<EmpresaResponse> AtualizarAsync(Guid id, EmpresaRequest request)
    {
        var empresa = await empresas.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Empresa não encontrada.");
        await Preencher(empresa, request);
        await empresas.SalvarAsync();
        return Mapear(empresa, 0, 0);
    }

    public async Task AlterarStatusAsync(Guid id, bool ativo)
    {
        var empresa = await empresas.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Empresa não encontrada.");
        empresa.Ativo = ativo;
        await empresas.SalvarAsync();
    }

    private async Task Preencher(Empresa empresa, EmpresaRequest request)
    {
        var cnpj = Documentos.SomenteDigitos(request.Cnpj);
        if (cnpj.Length > 0)
        {
            if (!Documentos.CnpjValido(cnpj)) throw new RegraNegocioException("CNPJ inválido.");
            if (await empresas.ExisteCnpjAsync(cnpj, empresa.Id)) throw new RegraNegocioException("Já existe uma empresa com este CNPJ.");
        }
        empresa.Nome = request.Nome.Trim();
        empresa.Cnpj = cnpj.Length > 0 ? cnpj : null;
    }

    private static EmpresaResponse Mapear(Empresa e, int departamentos, int colaboradores) =>
        new(e.Id, e.Nome, Documentos.FormatarCnpj(e.Cnpj), e.Ativo, e.CriadoEm, departamentos, colaboradores);
}

public class DepartamentoService(DepartamentoRepository departamentos, EmpresaRepository empresas)
{
    public async Task<List<DepartamentoResponse>> ListarAsync(Guid? empresaId, string? busca, bool? ativo) =>
        (await departamentos.ListarAsync(empresaId, busca, ativo)).Select(Mapear).ToList();

    public async Task<DepartamentoResponse> CriarAsync(DepartamentoRequest request)
    {
        var departamento = new Departamento();
        await Preencher(departamento, request);
        departamentos.Adicionar(departamento);
        await departamentos.SalvarAsync();
        return Mapear(departamento);
    }

    public async Task<DepartamentoResponse> AtualizarAsync(Guid id, DepartamentoRequest request)
    {
        var departamento = await departamentos.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Departamento não encontrado.");
        await Preencher(departamento, request);
        await departamentos.SalvarAsync();
        return Mapear(departamento);
    }

    public async Task AlterarStatusAsync(Guid id, bool ativo)
    {
        var departamento = await departamentos.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Departamento não encontrado.");
        departamento.Ativo = ativo;
        await departamentos.SalvarAsync();
    }

    private async Task Preencher(Departamento departamento, DepartamentoRequest request)
    {
        var empresa = await empresas.ObterPorIdAsync(request.EmpresaId!.Value) ?? throw new RegraNegocioException("Empresa não encontrada.");
        var nome = request.Nome.Trim();
        if (await departamentos.ExisteNomeAsync(empresa.Id, nome, departamento.Id))
            throw new RegraNegocioException("Já existe um departamento com este nome nesta empresa.");
        departamento.Empresa = empresa;
        departamento.EmpresaId = empresa.Id;
        departamento.Nome = nome;
    }

    private static DepartamentoResponse Mapear(Departamento d) => new(d.Id, d.EmpresaId, d.Empresa.Nome, d.Nome, d.Ativo, d.CriadoEm);
}

public class ColaboradorService(ColaboradorRepository colaboradores, EmpresaRepository empresas, DepartamentoRepository departamentos, TimeProvider relogio)
{
    public async Task<PagedResponse<ColaboradorResponse>> ListarAsync(ColaboradorFiltro filtro)
    {
        var (itens, total) = await colaboradores.ListarAsync(filtro);
        return new PagedResponse<ColaboradorResponse> { Items = itens.Select(Mapear).ToList(), Page = filtro.Page, PageSize = filtro.PageSize, TotalItems = total };
    }

    public async Task<ColaboradorResponse> ObterAsync(Guid id) =>
        Mapear(await colaboradores.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Colaborador não encontrado."));

    public async Task<ColaboradorResponse> CriarAsync(ColaboradorRequest request)
    {
        var colaborador = new Colaborador();
        await Preencher(colaborador, request, criando: true);
        colaboradores.Adicionar(colaborador);
        await colaboradores.SalvarAsync();
        return Mapear(colaborador);
    }

    public async Task<ColaboradorResponse> AtualizarAsync(Guid id, ColaboradorRequest request)
    {
        var colaborador = await colaboradores.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Colaborador não encontrado.");
        if (colaborador.AnonimizadoEm is not null) throw new RegraNegocioException("Colaborador anonimizado não pode ser alterado.");
        await Preencher(colaborador, request, criando: false);
        await colaboradores.SalvarAsync();
        return Mapear(colaborador);
    }

    public async Task AlterarStatusAsync(Guid id, bool ativo)
    {
        var colaborador = await colaboradores.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Colaborador não encontrado.");
        if (colaborador.AnonimizadoEm is not null) throw new RegraNegocioException("Colaborador anonimizado não pode ser reativado.");
        if (colaborador.Ativo == ativo) return;
        colaborador.Ativo = ativo;
        colaborador.InativadoEm = ativo ? null : relogio.GetUtcNow().UtcDateTime;
        await colaboradores.SalvarAsync();
    }

    private async Task Preencher(Colaborador c, ColaboradorRequest request, bool criando)
    {
        if (!TiposColaborador.Todos.Contains(request.Tipo)) throw new RegraNegocioException("Tipo inválido.");

        var empresa = await empresas.ObterPorIdAsync(request.EmpresaId!.Value) ?? throw new RegraNegocioException("Empresa não encontrada.");
        Departamento? departamento = null;
        if (request.DepartamentoId.HasValue)
        {
            departamento = await departamentos.ObterPorIdAsync(request.DepartamentoId.Value) ?? throw new RegraNegocioException("Departamento não encontrado.");
            if (departamento.EmpresaId != empresa.Id) throw new RegraNegocioException("O departamento não pertence à empresa selecionada.");
        }

        // CPF: na edição, null mantém o valor atual (a tela nunca recebe o CPF completo).
        if (request.Cpf is not null || criando)
        {
            var cpf = Documentos.SomenteDigitos(request.Cpf);
            if (cpf.Length > 0)
            {
                if (!Documentos.CpfValido(cpf)) throw new RegraNegocioException("CPF inválido.");
                if (await colaboradores.ExisteCpfAsync(cpf, c.Id)) throw new RegraNegocioException("Já existe um colaborador com este CPF.");
            }
            c.Cpf = cpf.Length > 0 ? cpf : null;
        }

        c.Empresa = empresa;
        c.EmpresaId = empresa.Id;
        c.Departamento = departamento;
        c.DepartamentoId = departamento?.Id;
        c.Nome = request.Nome.Trim();
        c.Email = request.Email.Trim().ToLowerInvariant();
        c.Telefone = string.IsNullOrWhiteSpace(request.Telefone) ? null : request.Telefone.Trim();
        c.Cargo = string.IsNullOrWhiteSpace(request.Cargo) ? null : request.Cargo.Trim();
        c.Tipo = request.Tipo;
    }

    private static ColaboradorResponse Mapear(Colaborador c)
    {
        var ultima = c.Avaliacoes.Where(a => a.Status == StatusAvaliacao.Concluida).MaxBy(a => a.ConcluidaEm);
        return new(c.Id, c.EmpresaId, c.Empresa.Nome, c.DepartamentoId, c.Departamento?.Nome, c.Nome, c.Email,
            Documentos.MascararCpf(c.Cpf), c.Telefone, c.Cargo, c.Tipo, c.Ativo, c.CriadoEm, ultima?.Perfil, ultima?.ConcluidaEm, c.AnonimizadoEm);
    }
}
