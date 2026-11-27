namespace MiniPay.Application.Excecoes;

/// <summary>Representa uma falha segura durante a comunicação com o gateway.</summary>
public sealed class FalhaGatewayException(string mensagem, Exception? excecaoInterna = null)
    : Exception(mensagem, excecaoInterna);
