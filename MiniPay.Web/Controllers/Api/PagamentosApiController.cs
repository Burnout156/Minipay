using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using MiniPay.Application.Contratos;
using MiniPay.Application.Excecoes;

namespace MiniPay.Web.Controllers.Api;

/// <summary>API REST para criação e consulta de pagamentos.</summary>
[ApiController]
[Route("api/pagamentos")]
public sealed class PagamentosApiController(IPagamentoServico servico) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken cancelamento) =>
        Ok((await servico.ListarAsync(cancelamento)).Select(Mapear));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Obter(Guid id, CancellationToken cancelamento)
    {
        var pagamento = await servico.ObterAsync(id, cancelamento);
        return pagamento is null ? NotFound() : Ok(Mapear(pagamento));
    }

    [HttpPost]
    public async Task<IActionResult> Criar(CriarPagamentoRequisicao requisicao, CancellationToken cancelamento)
    {
        try
        {
            var pagamento = await servico.IniciarPixAsync(requisicao.CobrancaId, cancelamento);
            return CreatedAtAction(nameof(Obter), new { id = pagamento.Id }, Mapear(pagamento));
        }
        catch (RegraNegocioException excecao)
        {
            return Conflict(new ProblemDetails { Title = "Pagamento não permitido", Detail = excecao.Message, Status = 409 });
        }
        catch (FalhaGatewayException excecao)
        {
            return StatusCode(503, new ProblemDetails { Title = "Gateway indisponível", Detail = excecao.Message, Status = 503 });
        }
    }

    private static object Mapear(Domain.Entidades.Pagamento pagamento) => new
    {
        pagamento.Id,
        pagamento.CobrancaId,
        pagamento.PagamentoExternoId,
        pagamento.Metodo,
        pagamento.Situacao,
        pagamento.Valor,
        Moeda = pagamento.Moeda.Codigo,
        pagamento.UrlCheckout,
        pagamento.CodigoPix,
        pagamento.CriadoEm,
        pagamento.AtualizadoEm,
        pagamento.PagoEm
    };

    public sealed class CriarPagamentoRequisicao
    {
        [Required] public Guid CobrancaId { get; init; }
    }
}
