using MiniPay.Domain.Enumeracoes;

namespace MiniPay.Domain.Entidades;

/// <summary>
/// Registra uma mudança ou ocorrência relevante na vida de um pagamento.
/// </summary>
public sealed class EventoPagamento
{
    /// <summary>Identificador único do evento.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Identificador do pagamento relacionado.</summary>
    public Guid PagamentoId { get; set; }

    /// <summary>Pagamento ao qual o evento pertence.</summary>
    public Pagamento Pagamento { get; set; } = null!;

    /// <summary>Nome do tipo de evento ocorrido.</summary>
    public string TipoEvento { get; set; } = string.Empty;

    /// <summary>Situação conhecida antes do evento.</summary>
    public SituacaoPagamento? SituacaoAnterior { get; set; }

    /// <summary>Situação resultante depois do evento.</summary>
    public SituacaoPagamento NovaSituacao { get; set; }

    /// <summary>Identificador externo usado para evitar eventos duplicados.</summary>
    public string? EventoExternoId { get; set; }

    /// <summary>Descrição sanitizada do que ocorreu.</summary>
    public string? Descricao { get; set; }

    /// <summary>Data e hora UTC em que o evento foi registrado.</summary>
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
