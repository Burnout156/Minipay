using MiniPay.Application.Modelos;
using MiniPay.Domain.Entidades;

namespace MiniPay.Application.Contratos;

/// <summary>Operações de criação e consulta de cobranças.</summary>
public interface ICobrancaServico
{
    Task<IReadOnlyList<Cobranca>> ListarAsync(CancellationToken cancelamento = default);
    Task<Cobranca?> ObterAsync(Guid id, CancellationToken cancelamento = default);
    Task<Cobranca> CriarAsync(CobrancaEntrada entrada, CancellationToken cancelamento = default);
}
