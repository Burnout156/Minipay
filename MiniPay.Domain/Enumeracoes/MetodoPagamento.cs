namespace MiniPay.Domain.Enumeracoes;

/// <summary>Métodos de pagamento previstos pelo domínio.</summary>
public enum MetodoPagamento
{
    Pix = 0,
    CartaoCredito = 1,
    CartaoDebito = 2,
    Boleto = 3
}
