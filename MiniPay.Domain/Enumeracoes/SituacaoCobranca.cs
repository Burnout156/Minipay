namespace MiniPay.Domain.Enumeracoes;

/// <summary>Possíveis situações de uma cobrança.</summary>
public enum SituacaoCobranca
{
    Pendente = 0,
    Paga = 1,
    Cancelada = 2,
    Expirada = 3
}
