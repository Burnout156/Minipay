using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using MiniPay.Application.Contratos;
using MiniPay.Application.Excecoes;
using MiniPay.Application.Modelos;
using MiniPay.Domain.Entidades;
using MiniPay.Domain.Enumeracoes;

namespace MiniPay.Infrastructure.Pagamentos;

/// <summary>Adapta a API Pix do Sandbox Juntos Se Faz ao contrato interno do MiniPay.</summary>
public sealed class JuntosSeFazGateway(HttpClient clienteHttp, IOptions<JuntosSeFazOpcoes> opcoes) : IGatewayPagamento
{
    private static readonly HashSet<string> SituacoesSimuladasPermitidas =
        new(StringComparer.OrdinalIgnoreCase) { "pending", "approved", "declined", "failed" };

    /// <summary>Cria um Pix simulado no ambiente staging do Juntos Se Faz.</summary>
    public async Task<ResultadoGateway> CriarPixAsync(Pagamento pagamento, CancellationToken cancelamento = default)
    {
        var configuracao = opcoes.Value;
        if (string.IsNullOrWhiteSpace(configuracao.TokenAcesso))
            throw new FalhaGatewayException("Configure o token Sandbox do Juntos Se Faz nos User Secrets.");

        var situacaoSimulada = configuracao.SituacaoSimulada.Trim();
        if (situacaoSimulada.Length > 0 && !SituacoesSimuladasPermitidas.Contains(situacaoSimulada))
            throw new FalhaGatewayException(
                "A situação simulada deve ser pending, approved, declined, failed ou ficar em branco.");

        var requisicao = new RequisicaoPix
        {
            Valor = pagamento.Valor,
            Moeda = pagamento.Moeda.Codigo,
            Referencia = pagamento.Id.ToString("N"),
            Metodo = "pix",
            Descricao = pagamento.Cobranca.Descricao,
            Situacao = situacaoSimulada.Length == 0 ? null : situacaoSimulada
        };

        using var mensagem = new HttpRequestMessage(HttpMethod.Post, "pix")
        {
            Content = JsonContent.Create(requisicao)
        };
        mensagem.Headers.Authorization = new AuthenticationHeaderValue("Bearer", configuracao.TokenAcesso.Trim());

        try
        {
            using var resposta = await clienteHttp.SendAsync(mensagem, cancelamento);
            var conteudo = await resposta.Content.ReadFromJsonAsync<RespostaPix>(cancellationToken: cancelamento);

            if (!resposta.IsSuccessStatusCode || conteudo is null || string.IsNullOrWhiteSpace(conteudo.Id))
                throw new FalhaGatewayException(MapearErro(conteudo?.Erro, (int)resposta.StatusCode));

            return new ResultadoGateway(
                conteudo.Id,
                MapearSituacao(conteudo.Situacao),
                null,
                conteudo.CodigoPix,
                null);
        }
        catch (FalhaGatewayException)
        {
            throw;
        }
        catch (Exception excecao) when (excecao is HttpRequestException or TaskCanceledException)
        {
            throw new FalhaGatewayException(
                "Não foi possível confirmar a criação do Pix no Juntos Se Faz.", excecao);
        }
    }

    private static SituacaoPagamento MapearSituacao(string? situacao) => situacao?.ToLowerInvariant() switch
    {
        "approved" => SituacaoPagamento.Pago,
        "declined" or "failed" => SituacaoPagamento.Falhou,
        _ => SituacaoPagamento.Pendente
    };

    private static string MapearErro(string? erro, int codigoHttp) => erro switch
    {
        "invalid_token" => "O token Sandbox do Juntos Se Faz é inválido ou não foi ativado.",
        "sandbox_unavailable" => "O Sandbox do Juntos Se Faz está indisponível ou sem token no servidor.",
        "invalid_amount" => "O Juntos Se Faz recusou o valor do pagamento.",
        _ => $"O Juntos Se Faz recusou a criação do Pix (HTTP {codigoHttp})."
    };

    private sealed class RequisicaoPix
    {
        [JsonPropertyName("amount")] public decimal Valor { get; init; }
        [JsonPropertyName("currency")] public string Moeda { get; init; } = "BRL";
        [JsonPropertyName("reference")] public string Referencia { get; init; } = string.Empty;
        [JsonPropertyName("method")] public string Metodo { get; init; } = "pix";
        [JsonPropertyName("description")] public string Descricao { get; init; } = string.Empty;
        [JsonPropertyName("status")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Situacao { get; init; }
    }

    private sealed class RespostaPix
    {
        [JsonPropertyName("id")] public string? Id { get; init; }
        [JsonPropertyName("status")] public string? Situacao { get; init; }
        [JsonPropertyName("pix_code")] public string? CodigoPix { get; init; }
        [JsonPropertyName("error")] public string? Erro { get; init; }
    }
}
