using MiniPay.Domain.Enumeracoes;
using MiniPay.Domain.ObjetosValor;

namespace MiniPay.Domain.Entidades;

/// <summary>
/// Representa uma tentativa de pagamento enviada a um gateway.
/// </summary>
public sealed class Pagamento
{
    /// <summary>Identificador interno e estável do pagamento.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Identificador da cobrança que originou o pagamento.</summary>
    public Guid CobrancaId { get; set; }

    /// <summary>Cobrança que originou o pagamento.</summary>
    public Cobranca Cobranca { get; set; } = null!;

    /// <summary>Identificador devolvido pelo gateway de pagamento.</summary>
    public string? PagamentoExternoId { get; set; }

    /// <summary>Gateway responsável pelo processamento.</summary>
    public GatewayPagamento Gateway { get; set; }

    /// <summary>Método escolhido para realizar o pagamento.</summary>
    public MetodoPagamento Metodo { get; set; }

    /// <summary>Situação atual conhecida pelo MiniPay.</summary>
    public SituacaoPagamento Situacao { get; set; } = SituacaoPagamento.Pendente;

    /// <summary>Valor obtido da cobrança no servidor.</summary>
    public decimal Valor { get; set; }

    /// <summary>Moeda controlada pelo domínio utilizada no pagamento.</summary>
    public Moeda Moeda { get; set; } = Moeda.Real;

    /// <summary>Endereço de checkout fornecido pelo gateway, quando disponível.</summary>
    public string? UrlCheckout { get; set; }

    /// <summary>Código Pix Copia e Cola devolvido pelo gateway.</summary>
    public string? CodigoPix { get; set; }

    /// <summary>Imagem do QR Code em URL ou Data URI devolvida pelo gateway.</summary>
    public string? ImagemCodigoPix { get; set; }

    /// <summary>Motivo sanitizado da falha, sem informações sensíveis.</summary>
    public string? MotivoFalha { get; set; }

    /// <summary>Data e hora UTC em que a tentativa foi criada.</summary>
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    /// <summary>Data e hora UTC da última atualização.</summary>
    public DateTime? AtualizadoEm { get; set; }

    /// <summary>Data e hora UTC da confirmação do pagamento.</summary>
    public DateTime? PagoEm { get; set; }

    /// <summary>Histórico das mudanças ocorridas no pagamento.</summary>
    public ICollection<EventoPagamento> Eventos { get; set; } = [];
}
