using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MiniPay.Web.Models;
using MiniPay.Application.Contratos;
using MiniPay.Domain.Enumeracoes;

namespace MiniPay.Web.Controllers;

/// <summary>
/// Exibe a página inicial e o retorno seguro para erros inesperados.
/// </summary>
public sealed class InicioController(ICobrancaServico cobrancas, IPagamentoServico pagamentos) : Controller
{
    /// <summary>Exibe a página inicial do MiniPay.</summary>
    public async Task<IActionResult> Index(CancellationToken cancelamento)
    {
        var listaCobrancas = await cobrancas.ListarAsync(cancelamento);
        var listaPagamentos = await pagamentos.ListarAsync(cancelamento);
        return View(new PainelViewModel
        {
            TotalRecebido = listaPagamentos.Where(item => item.Situacao == SituacaoPagamento.Pago).Sum(item => item.Valor),
            TotalPendente = listaCobrancas.Where(item => item.Situacao == SituacaoCobranca.Pendente).Sum(item => item.Valor),
            QuantidadePagamentos = listaPagamentos.Count,
            UltimosPagamentos = listaPagamentos.Take(5).ToList()
        });
    }

    /// <summary>Exibe uma mensagem segura e o identificador da requisição com erro.</summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Erro()
    {
        return View(new ModeloErro
        {
            IdentificadorRequisicao = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
