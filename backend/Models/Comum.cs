namespace Disc.Api.Models;

public class PagedResponse<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalItems { get; init; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling((double)TotalItems / PageSize);
}

/// <summary>Filtro padrão das listagens paginadas.</summary>
public class FiltroPaginado
{
    private int _page = 1;
    private int _pageSize = 10;

    public int Page { get => _page; set => _page = Math.Max(1, value); }
    public int PageSize { get => _pageSize; set => _pageSize = Math.Clamp(value, 1, 100); }

    /// <summary>Texto livre (nome, e-mail etc.).</summary>
    public string? Busca { get; set; }

    /// <summary>Quando informado, filtra por ativos (true) ou inativos (false).</summary>
    public bool? Ativo { get; set; }
}

public record AlterarStatusRequest(bool Ativo);

public record ErroResponse(string Mensagem);
