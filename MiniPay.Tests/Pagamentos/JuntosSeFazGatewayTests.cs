using System.Net;
using System.Text;
using Microsoft.Extensions.Options;
using MiniPay.Application.Excecoes;
using MiniPay.Domain.Entidades;
using MiniPay.Domain.Enumeracoes;
using MiniPay.Infrastructure.Pagamentos;

namespace MiniPay.Tests.Pagamentos;

/// <summary>Valida o contrato HTTP utilizado na integração com o Sandbox Juntos Se Faz.</summary>
public sealed class JuntosSeFazGatewayTests
{
    [Fact]
    public async Task CriarPix_deve_enviar_token_e_mapear_pagamento_aprovado()
    {
        var manipulador = new ManipuladorHttp((requisicao, corpo) =>
        {
            Assert.Equal(HttpMethod.Post, requisicao.Method);
            Assert.Equal("Bearer", requisicao.Headers.Authorization?.Scheme);
            Assert.Equal("token-teste", requisicao.Headers.Authorization?.Parameter);
            Assert.Contains("\"amount\":39.90", corpo);
            Assert.Contains("\"currency\":\"BRL\"", corpo);
            Assert.Contains("\"method\":\"pix\"", corpo);
            Assert.Contains("\"status\":\"approved\"", corpo);
            return Resposta(HttpStatusCode.Created,
                """{"id":"pix_123","status":"approved","pix_code":"PIX_SIMULADO"}""");
        });
        var gateway = CriarGateway(manipulador, "approved");

        var resultado = await gateway.CriarPixAsync(CriarPagamento());

        Assert.Equal("pix_123", resultado.IdentificadorExterno);
        Assert.Equal(SituacaoPagamento.Pago, resultado.Situacao);
        Assert.Equal("PIX_SIMULADO", resultado.CodigoPix);
    }

    [Fact]
    public async Task CriarPix_deve_traduzir_erro_de_token()
    {
        var gateway = CriarGateway(new ManipuladorHttp((_, _) =>
            Resposta(HttpStatusCode.Unauthorized, """{"error":"invalid_token"}""")));

        var excecao = await Assert.ThrowsAsync<FalhaGatewayException>(() => gateway.CriarPixAsync(CriarPagamento()));

        Assert.Contains("token Sandbox", excecao.Message);
    }

    [Theory]
    [InlineData("pending", SituacaoPagamento.Pendente)]
    [InlineData("declined", SituacaoPagamento.Falhou)]
    [InlineData("failed", SituacaoPagamento.Falhou)]
    [InlineData("estado_desconhecido", SituacaoPagamento.Pendente)]
    public async Task CriarPix_deve_mapear_situacoes_sem_aprovar_estado_desconhecido(
        string situacaoExterna,
        SituacaoPagamento situacaoEsperada)
    {
        var gateway = CriarGateway(new ManipuladorHttp((_, _) => Resposta(
            HttpStatusCode.Created,
            $$"""{"id":"pix_123","status":"{{situacaoExterna}}","pix_code":"PIX_SIMULADO"}""")));

        var resultado = await gateway.CriarPixAsync(CriarPagamento());

        Assert.Equal(situacaoEsperada, resultado.Situacao);
    }

    [Fact]
    public async Task CriarPix_deve_rejeitar_situacao_simulada_nao_documentada()
    {
        var gateway = CriarGateway(new ManipuladorHttp((_, _) =>
            throw new InvalidOperationException("A requisição HTTP não deveria ser enviada.")), "cancelled");

        var excecao = await Assert.ThrowsAsync<FalhaGatewayException>(() => gateway.CriarPixAsync(CriarPagamento()));

        Assert.Contains("situação simulada", excecao.Message);
    }

    private static JuntosSeFazGateway CriarGateway(ManipuladorHttp manipulador, string situacao = "") =>
        new(new HttpClient(manipulador) { BaseAddress = new Uri("https://sandbox.exemplo/api/v1/") },
            Options.Create(new JuntosSeFazOpcoes { TokenAcesso = "token-teste", SituacaoSimulada = situacao }));

    private static Pagamento CriarPagamento()
    {
        var cliente = new Cliente { Nome = "Cliente", Email = "cliente@teste.com" };
        var cobranca = new Cobranca { Cliente = cliente, Descricao = "Pedido de teste", Valor = 39.90m };
        return new Pagamento { Cobranca = cobranca, Valor = cobranca.Valor };
    }

    private static HttpResponseMessage Resposta(HttpStatusCode codigo, string json) => new(codigo)
    {
        Content = new StringContent(json, Encoding.UTF8, "application/json")
    };

    private sealed class ManipuladorHttp(Func<HttpRequestMessage, string, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var corpo = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            return responder(request, corpo);
        }
    }
}
