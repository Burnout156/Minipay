using MiniPay.Domain.Entidades;

namespace MiniPay.Web.Models;

/// <summary>Dados resumidos apresentados na página inicial.</summary>
public sealed class PainelViewModel
{
    public decimal TotalRecebido { get; init; }
    public decimal TotalPendente { get; init; }
    public int QuantidadePagamentos { get; init; }
    public IReadOnlyList<Pagamento> UltimosPagamentos { get; init; } = [];
}
