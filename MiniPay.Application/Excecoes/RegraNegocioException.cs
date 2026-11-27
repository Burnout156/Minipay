namespace MiniPay.Application.Excecoes;

/// <summary>Representa uma violação esperada de regra de negócio.</summary>
public sealed class RegraNegocioException(string mensagem) : Exception(mensagem);
