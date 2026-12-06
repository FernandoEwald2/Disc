namespace Disc.Api.Services;

/// <summary>Violação de regra de negócio. Vira HTTP 400 com a mensagem.</summary>
public class RegraNegocioException(string mensagem) : Exception(mensagem);

/// <summary>Registro não encontrado. Vira HTTP 404.</summary>
public class NaoEncontradoException(string mensagem = "Registro não encontrado.") : Exception(mensagem);
