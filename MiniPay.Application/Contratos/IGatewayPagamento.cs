using MiniPay.Application.Modelos;
using MiniPay.Domain.Entidades;

namespace MiniPay.Application.Contratos;

/// <summary>Contrato independente do provedor para criação de pagamentos.</summary>
public interface IGatewayPagamento
{
    Task<ResultadoGateway> CriarPixAsync(Pagamento pagamento, CancellationToken cancelamento = default);
}
