using Disc.Api.Models;
using Disc.Api.Repositories;
using Disc.Api.Services;

namespace Disc.Tests;

public class ColaboradorServiceTests
{
    private static ColaboradorService Service(Disc.Api.Context.AppDbContext db) =>
        new(new ColaboradorRepository(db), new EmpresaRepository(db), new DepartamentoRepository(db), TimeProvider.System);

    [Fact]
    public async Task Cpf_e_validado_salvo_sem_mascara_e_devolvido_mascarado()
    {
        using var db = TestHelper.NovoContexto();
        var (empresa, _, _) = TestHelper.CriarColaborador(db);
        var service = Service(db);

        var criado = await service.CriarAsync(new ColaboradorRequest { EmpresaId = empresa.Id, Nome = "João", Email = "joao@x.com", Cpf = "529.982.247-25", Tipo = "Candidato" });

        Assert.Equal("***.***.***-25", criado.CpfMascarado);
        Assert.Equal("52998224725", db.Colaboradores.Single(c => c.Id == criado.Id).Cpf);
        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            service.CriarAsync(new ColaboradorRequest { EmpresaId = empresa.Id, Nome = "X", Email = "x@x.com", Cpf = "123.456.789-00", Tipo = "Colaborador" }));
    }

    [Fact]
    public async Task Edicao_sem_cpf_mantem_o_cpf_atual()
    {
        using var db = TestHelper.NovoContexto();
        var (empresa, _, _) = TestHelper.CriarColaborador(db);
        var service = Service(db);
        var criado = await service.CriarAsync(new ColaboradorRequest { EmpresaId = empresa.Id, Nome = "João", Email = "joao@x.com", Cpf = "52998224725", Tipo = "Colaborador" });

        await service.AtualizarAsync(criado.Id, new ColaboradorRequest { EmpresaId = empresa.Id, Nome = "João Silva", Email = "joao@x.com", Cpf = null, Tipo = "Colaborador" });

        Assert.Equal("52998224725", db.Colaboradores.Single(c => c.Id == criado.Id).Cpf);
    }

    [Fact]
    public async Task Departamento_precisa_ser_da_mesma_empresa()
    {
        using var db = TestHelper.NovoContexto();
        var (_, departamento, _) = TestHelper.CriarColaborador(db);
        var outra = new Disc.Api.Entities.Empresa { Nome = "Outra" };
        db.Empresas.Add(outra);
        db.SaveChanges();

        await Assert.ThrowsAsync<RegraNegocioException>(() => Service(db).CriarAsync(new ColaboradorRequest
        {
            EmpresaId = outra.Id, DepartamentoId = departamento.Id, Nome = "X", Email = "x@x.com", Tipo = "Colaborador",
        }));
    }
}
