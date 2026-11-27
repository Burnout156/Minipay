using MiniPay.Domain.Enumeracoes;
using MiniPay.Domain.ObjetosValor;

namespace MiniPay.Domain.Entidades;

/// <summary>
/// Representa um valor que deve ser pago por um cliente.
/// </summary>
public sealed class Cobranca
{
    /// <summary>Identificador único da cobrança.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Identificador do cliente responsável pela cobrança.</summary>
    public Guid ClienteId { get; set; }

    /// <summary>Cliente responsável pela cobrança.</summary>
    public Cliente Cliente { get; set; } = null!;

    /// <summary>Descrição apresentada ao cliente no momento do pagamento.</summary>
    public string Descricao { get; set; } = string.Empty;

    /// <summary>Valor monetário da cobrança.</summary>
    public decimal Valor { get; set; }

    /// <summary>Moeda controlada pelo domínio; atualmente somente real brasileiro.</summary>
    public Moeda Moeda { get; set; } = Moeda.Real;

    /// <summary>Situação atual da cobrança.</summary>
    public SituacaoCobranca Situacao { get; set; } = SituacaoCobranca.Pendente;

    /// <summary>Data e hora UTC em que a cobrança foi criada.</summary>
    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;

    /// <summary>Data e hora UTC de vencimento, quando informada.</summary>
    public DateTime? VencimentoEm { get; set; }

    /// <summary>Tentativas de pagamento realizadas para a cobrança.</summary>
    public ICollection<Pagamento> Pagamentos { get; set; } = [];
}
