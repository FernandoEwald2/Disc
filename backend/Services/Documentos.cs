namespace Disc.Api.Services;

/// <summary>Validação, normalização e mascaramento de CPF/CNPJ.</summary>
public static class Documentos
{
    public static string SomenteDigitos(string? valor) => new((valor ?? "").Where(char.IsDigit).ToArray());

    public static bool CpfValido(string cpf)
    {
        if (cpf.Length != 11 || cpf.Distinct().Count() == 1) return false;
        return DigitoConfere(cpf, 9, [10, 9, 8, 7, 6, 5, 4, 3, 2]) && DigitoConfere(cpf, 10, [11, 10, 9, 8, 7, 6, 5, 4, 3, 2]);
    }

    public static bool CnpjValido(string cnpj)
    {
        if (cnpj.Length != 14 || cnpj.Distinct().Count() == 1) return false;
        return DigitoConfere(cnpj, 12, [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]) && DigitoConfere(cnpj, 13, [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]);
    }

    private static bool DigitoConfere(string doc, int posicao, int[] pesos)
    {
        var soma = pesos.Select((p, i) => (doc[i] - '0') * p).Sum();
        var resto = soma % 11;
        var digito = resto < 2 ? 0 : 11 - resto;
        return doc[posicao] - '0' == digito;
    }

    /// <summary>Exibe apenas os 2 últimos dígitos: ***.***.***-12</summary>
    public static string? MascararCpf(string? cpf) => string.IsNullOrEmpty(cpf) ? null : $"***.***.***-{cpf[^2..]}";

    public static string? FormatarCnpj(string? cnpj) =>
        cnpj is { Length: 14 } ? $"{cnpj[..2]}.{cnpj[2..5]}.{cnpj[5..8]}/{cnpj[8..12]}-{cnpj[12..]}" : cnpj;
}
