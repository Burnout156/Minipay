using MiniPay.Domain.Entidades;

namespace MiniPay.Application.Contratos;

/// <summary>Coordena tentativas de pagamento e mudanças de situação.</summary>
public interface IPagamentoServico
{
    Task<IReadOnlyList<Pagamento>> ListarAsync(CancellationToken cancelamento = default);
    Task<Pagamento?> ObterAsync(Guid id, CancellationToken cancelamento = default);
    Task<Pagamento> IniciarPixAsync(Guid cobrancaId, CancellationToken cancelamento = default);
    Task<bool> AtualizarPorNotificacaoAsync(string referenciaInterna, string identificadorExterno, string situacaoExterna, decimal valor, string moeda, string? eventoExternoId, CancellationToken cancelamento = default);
}
