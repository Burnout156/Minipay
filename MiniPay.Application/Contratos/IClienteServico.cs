using MiniPay.Application.Modelos;
using MiniPay.Domain.Entidades;

namespace MiniPay.Application.Contratos;

/// <summary>Operações de cadastro e consulta de clientes.</summary>
public interface IClienteServico
{
    Task<IReadOnlyList<Cliente>> ListarAsync(CancellationToken cancelamento = default);
    Task<Cliente?> ObterAsync(Guid id, CancellationToken cancelamento = default);
    Task<Cliente> CriarAsync(ClienteEntrada entrada, CancellationToken cancelamento = default);
}
