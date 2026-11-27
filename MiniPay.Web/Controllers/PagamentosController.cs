using Microsoft.AspNetCore.Mvc;
using MiniPay.Application.Contratos;
using MiniPay.Application.Excecoes;

namespace MiniPay.Web.Controllers;

/// <summary>Disponibiliza o início e o histórico de pagamentos.</summary>
public sealed class PagamentosController(IPagamentoServico servico) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancelamento) =>
        View(await servico.ListarAsync(cancelamento));

    public async Task<IActionResult> Detalhes(Guid id, CancellationToken cancelamento)
    {
        var pagamento = await servico.ObterAsync(id, cancelamento);
        return pagamento is null ? NotFound() : View(pagamento);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> IniciarPix(Guid cobrancaId, CancellationToken cancelamento)
    {
        try
        {
            var pagamento = await servico.IniciarPixAsync(cobrancaId, cancelamento);
            return RedirectToAction(nameof(Detalhes), new { id = pagamento.Id });
        }
        catch (Exception excecao) when (excecao is RegraNegocioException or FalhaGatewayException)
        {
            TempData["Erro"] = excecao.Message;
            return RedirectToAction("Detalhes", "Cobrancas", new { id = cobrancaId });
        }
    }
}
