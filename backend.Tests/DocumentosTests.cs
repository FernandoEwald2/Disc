using Disc.Api.Services;

namespace Disc.Tests;

public class DocumentosTests
{
    [Theory]
    [InlineData("52998224725", true)]
    [InlineData("11111111111", false)]
    [InlineData("52998224724", false)]
    [InlineData("123", false)]
    public void Valida_cpf(string cpf, bool esperado) => Assert.Equal(esperado, Documentos.CpfValido(cpf));

    [Theory]
    [InlineData("11222333000181", true)]
    [InlineData("11111111111111", false)]
    [InlineData("11222333000180", false)]
    public void Valida_cnpj(string cnpj, bool esperado) => Assert.Equal(esperado, Documentos.CnpjValido(cnpj));

    [Fact]
    public void Cpf_e_mascarado_mostrando_apenas_os_dois_ultimos_digitos()
    {
        Assert.Equal("***.***.***-25", Documentos.MascararCpf("52998224725"));
        Assert.Null(Documentos.MascararCpf(null));
    }

    [Fact]
    public void Remove_mascara() => Assert.Equal("52998224725", Documentos.SomenteDigitos("529.982.247-25"));
}
