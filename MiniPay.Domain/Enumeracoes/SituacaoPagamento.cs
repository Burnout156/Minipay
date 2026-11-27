namespace MiniPay.Domain.Enumeracoes;

/// <summary>Possíveis situações de uma tentativa de pagamento.</summary>
public enum SituacaoPagamento
{
    Pendente = 0,
    Processando = 1,
    Pago = 2,
    Falhou = 3,
    Cancelado = 4,
    Reembolsado = 5,
    Expirado = 6
}
