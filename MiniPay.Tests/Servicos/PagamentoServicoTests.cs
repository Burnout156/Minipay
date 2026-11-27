using MiniPay.Application.Contratos;
using MiniPay.Application.Excecoes;
using MiniPay.Application.Modelos;
using MiniPay.Domain.Entidades;
using MiniPay.Domain.Enumeracoes;
using MiniPay.Infrastructure.Servicos;
using MiniPay.Domain.ObjetosValor;

namespace MiniPay.Tests.Servicos;

/// <summary>Testa duplicidade e persistência das tentativas de pagamento.</summary>
public sealed class PagamentoServicoTests
{
    [Fact]
    public async Task IniciarPix_deve_impedir_segunda_tentativa_ativa()
    {
        await using var ambiente = await AmbienteBanco.CriarAsync();
        var cliente = new Cliente { Nome = "Cliente", Email = "cliente@teste.com", Documento = DocumentoFiscal.Criar("529.982.247-25") };
        var cobranca = new Cobranca { Cliente = cliente, ClienteId = cliente.Id, Descricao = "Serviço", Valor = 50m };
        ambiente.Contexto.AddRange(cliente, cobranca);
        await ambiente.Contexto.SaveChangesAsync();
        var servico = new PagamentoServico(ambiente.Contexto, new GatewayFalso());

        await servico.IniciarPixAsync(cobranca.Id);

        await Assert.ThrowsAsync<RegraNegocioException>(() => servico.IniciarPixAsync(cobranca.Id));
    }

    [Fact]
    public async Task IniciarPix_deve_marcar_cobranca_como_paga_quando_gateway_aprovar()
    {
        await using var ambiente = await AmbienteBanco.CriarAsync();
        var cliente = new Cliente { Nome = "Cliente", Email = "cliente@teste.com" };
        var cobranca = new Cobranca { Cliente = cliente, ClienteId = cliente.Id, Descricao = "Serviço", Valor = 50m };
        ambiente.Contexto.AddRange(cliente, cobranca);
        await ambiente.Contexto.SaveChangesAsync();
        var servico = new PagamentoServico(ambiente.Contexto, new GatewayAprovado());

        var pagamento = await servico.IniciarPixAsync(cobranca.Id);

        Assert.Equal(SituacaoPagamento.Pago, pagamento.Situacao);
        Assert.Equal(SituacaoCobranca.Paga, pagamento.Cobranca.Situacao);
        Assert.NotNull(pagamento.PagoEm);
        Assert.Equal(GatewayPagamento.JuntosSeFaz, pagamento.Gateway);
    }

    private sealed class GatewayFalso : IGatewayPagamento
    {
        public Task<ResultadoGateway> CriarPixAsync(Pagamento pagamento, CancellationToken cancelamento = default) =>
            Task.FromResult(new ResultadoGateway("externo-1", SituacaoPagamento.Processando, null, "pix", null));
    }

    private sealed class GatewayAprovado : IGatewayPagamento
    {
        public Task<ResultadoGateway> CriarPixAsync(Pagamento pagamento, CancellationToken cancelamento = default) =>
            Task.FromResult(new ResultadoGateway("pix-aprovado", SituacaoPagamento.Pago, null, "pix", null));
    }
}
